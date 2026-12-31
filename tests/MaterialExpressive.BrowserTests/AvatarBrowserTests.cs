using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

namespace MaterialExpressive.BrowserTests;

[NotInParallel]
public sealed class AvatarBrowserTests
{
    private static WebApplication? host;
    private static string baseUrl = "";
    private static IPlaywright? playwright;

    [Before(Class)]
    public static async Task StartHostAsync()
    {
        var repoRoot = FindRepoRoot();
        var siteDir = Environment.GetEnvironmentVariable("NWB_DOCS_SITE")
            ?? Path.Combine(repoRoot, "artifacts", "docs-site");
        if (!File.Exists(Path.Combine(siteDir, "index.html")))
        {
            throw new FileNotFoundException("Publish samples/MaterialExpressive.Docs to artifacts/docs-site before running browser tests.", Path.Combine(siteDir, "index.html"));
        }

        int port;
        using (var tcp = new TcpListener(IPAddress.Loopback, 0))
        {
            tcp.Start();
            port = ((IPEndPoint)tcp.LocalEndpoint).Port;
        }

        baseUrl = $"http://127.0.0.1:{port}";

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { WebRootPath = siteDir });
        builder.WebHost.UseUrls(baseUrl);
        builder.Logging.ClearProviders();

        var app = builder.Build();
        var contentTypes = new FileExtensionContentTypeProvider();
        contentTypes.Mappings[".mjs"] = "text/javascript";
        contentTypes.Mappings[".wasm"] = "application/wasm";
        contentTypes.Mappings[".type-symbols"] = "application/octet-stream";

        var fileProvider = new PhysicalFileProvider(siteDir);
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = fileProvider });
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = fileProvider,
            ContentTypeProvider = contentTypes,
        });
        app.MapFallback(async ctx =>
        {
            // Keep missing image assets returning 404 so error-fallback tests trigger real browser img error events.
            if (ctx.Request.Path.Value?.StartsWith("/does-not-exist/", StringComparison.Ordinal) == true)
            {
                ctx.Response.StatusCode = 404;
                return;
            }

            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.SendFileAsync(Path.Combine(siteDir, "index.html"));
        });

        await app.StartAsync();
        host = app;
        playwright = await Playwright.CreateAsync();
    }

    [After(Class)]
    public static async Task StopHostAsync()
    {
        playwright?.Dispose();
        if (host is not null)
        {
            await host.StopAsync();
            await host.DisposeAsync();
        }
    }

    [Test]
    [Arguments("chromium")]
    [Arguments("firefox")]
    [Arguments("webkit")]
    public async Task AvatarDocsRenderInteractMirrorInRtlAndSurviveLifecycleCycles(string browserName)
    {
        await using var browser = browserName switch
        {
            "firefox" => await playwright!.Firefox.LaunchAsync(new() { Headless = true }),
            "webkit" => await playwright!.Webkit.LaunchAsync(new() { Headless = true }),
            _ => await LaunchChromiumAsync(),
        };

        var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var pageErrors = new List<string>();
        page.PageError += (_, err) => pageErrors.Add(err);

        // 1. Open overview page and navigate to Avatar via the "Extra" sidebar section.
        await page.GotoAsync(baseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("aside nav").GetByText("Extra", new() { Exact = true }).WaitForAsync();
        await page.Locator("aside nav").GetByRole(AriaRole.Link, new() { Name = "Avatar", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Avatar", Level = 1 }).WaitForAsync();

        // 2. Loaded image hides fallback and reports naturalWidth > 0 + data-state="loaded".
        var loadedAvatar = page.GetByTestId("avatar-loaded");
        var loadedImg = loadedAvatar.Locator("[data-slot=avatar-image]");
        await loadedImg.WaitForAsync();
        await page.WaitForFunctionAsync(
            "() => { const img = document.querySelector('[data-testid=\"avatar-loaded\"] [data-slot=\"avatar-image\"]'); return !!img && img.dataset.state === 'loaded' && img.complete && img.naturalWidth > 0; }");
        await Assert.That(await loadedAvatar.Locator("[data-slot=avatar-fallback]").CountAsync()).IsEqualTo(0);

        // 3. Fallback-only avatar renders initials without img.
        var fallbackOnly = page.GetByTestId("avatar-fallback-only");
        await Assert.That(await fallbackOnly.Locator("[data-slot=avatar-image]").CountAsync()).IsEqualTo(0);
        await Assert.That(await fallbackOnly.Locator("[data-slot=avatar-fallback]").InnerTextAsync()).IsEqualTo("JD");

        // 4. Broken image triggers @onerror, unmounts img, and shows ER fallback.
        var brokenAvatar = page.GetByTestId("avatar-broken-image");
        await page.WaitForFunctionAsync(
            "() => !document.querySelector('[data-testid=\"avatar-broken-image\"] [data-slot=\"avatar-image\"]')");
        await Assert.That(await brokenAvatar.Locator("[data-slot=avatar-fallback]").InnerTextAsync()).IsEqualTo("ER");

        // 5. Sizes match exact Tailwind dimensions (32, 40, 48, 64px).
        var expectedSizes = new (string TestId, double Px)[]
        {
            ("avatar-size-sm", 32),
            ("avatar-size-default", 40),
            ("avatar-size-lg", 48),
            ("avatar-size-xl", 64),
        };
        foreach (var (testId, px) in expectedSizes)
        {
            var box = await page.GetByTestId(testId).BoundingBoxAsync();
            await Assert.That(box).IsNotNull();
            await Assert.That(Math.Abs(box!.Width - px)).IsLessThanOrEqualTo(1.5);
            await Assert.That(Math.Abs(box.Height - px)).IsLessThanOrEqualTo(1.5);
        }

        // 6. Status dot is aria-hidden and mirrors from right (LTR) to left (RTL), and AvatarGroup mirrors too.
        var dotLtr = await GetDotAndGroupGeometryAsync(page);
        await Assert.That(dotLtr.DotAriaHidden).IsEqualTo("true");
        await Assert.That(dotLtr.DotCenterX).IsGreaterThan(dotLtr.AvatarCenterX);
        await Assert.That(dotLtr.SecondAvatarX).IsGreaterThan(dotLtr.FirstAvatarX);
        await Assert.That(dotLtr.SecondAvatarX).IsLessThan(dotLtr.FirstAvatarRight);

        // Switch to RTL and re-verify mirroring.
        await page.GetByTestId("dir-toggle").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[dir=\"rtl\"]') !== null");
        await page.GetByTestId("avatar-dot-online").WaitForAsync();
        var dotRtl = await GetDotAndGroupGeometryAsync(page);
        await Assert.That(dotRtl.DotCenterX).IsLessThan(dotRtl.AvatarCenterX);
        await Assert.That(dotRtl.SecondAvatarX).IsLessThan(dotRtl.FirstAvatarX);

        // Switch back to LTR.
        await page.GetByTestId("dir-toggle").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[dir=\"ltr\"]') !== null");

        // 7. Interactive playground transitions: valid -> broken -> empty -> valid, toggle dot, cycle size.
        await page.GetByTestId("src-broken").ClickAsync();
        await page.WaitForFunctionAsync(
            "() => !document.querySelector('[data-testid=\"avatar-interactive\"] [data-slot=\"avatar-image\"]') && document.querySelector('[data-testid=\"avatar-interactive\"] [data-slot=\"avatar-fallback\"]')?.textContent === 'NW'");

        await page.GetByTestId("src-empty").ClickAsync();
        await Assert.That(await page.GetByTestId("avatar-interactive").Locator("[data-slot=avatar-image]").CountAsync()).IsEqualTo(0);

        await page.GetByTestId("src-valid").ClickAsync();
        await page.WaitForFunctionAsync(
            "() => document.querySelector('[data-testid=\"avatar-interactive\"] [data-slot=\"avatar-image\"]')?.dataset.state === 'loaded'");
        await Assert.That(await page.GetByTestId("avatar-interactive").Locator("[data-slot=avatar-fallback]").CountAsync()).IsEqualTo(0);

        await page.GetByTestId("toggle-dot").ClickAsync();
        await Assert.That(await page.GetByTestId("avatar-interactive").Locator("[data-slot=avatar-dot]").CountAsync()).IsEqualTo(0);
        await page.GetByTestId("toggle-dot").ClickAsync();
        await Assert.That(await page.GetByTestId("avatar-interactive").Locator("[data-slot=avatar-dot]").CountAsync()).IsEqualTo(1);

        await page.GetByTestId("size-select").ClickAsync();
        await page.GetByRole(AriaRole.Option, new() { Name = "Extra large (xl)", Exact = true }).ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"avatar-interactive\"]')?.dataset.size === 'xl'");
        var xlBox = await page.GetByTestId("avatar-interactive").BoundingBoxAsync();
        await Assert.That(xlBox).IsNotNull();
        await Assert.That(Math.Abs(xlBox!.Width - 64f)).IsLessThanOrEqualTo(1.5f);

        // 8. Kit theme picker updates Avatar's semantic tokens (--primary on default dot) at runtime.
        var defaultDotBg = await page.GetByTestId("avatar-dot-default")
            .Locator("[data-slot=avatar-dot]")
            .EvaluateAsync<string>("el => getComputedStyle(el).backgroundColor");
        await page.GetByTestId("theme-picker").ClickAsync();
        await page.GetByRole(AriaRole.Option, new() { Name = "Ocean", Exact = true }).ClickAsync();
        await page.WaitForFunctionAsync(
            "(prev) => getComputedStyle(document.querySelector('[data-testid=\"avatar-dot-default\"] [data-slot=\"avatar-dot\"]')).backgroundColor !== prev",
            defaultDotBg);
        var oceanDotBg = await page.GetByTestId("avatar-dot-default")
            .Locator("[data-slot=avatar-dot]")
            .EvaluateAsync<string>("el => getComputedStyle(el).backgroundColor");
        await Assert.That(oceanDotBg).IsNotEqualTo(defaultDotBg);

        // 9. Dark theme toggle updates dark class on shell.
        await page.GetByTestId("theme-toggle").ClickAsync();
        await Assert.That(await page.Locator(".dark").CountAsync()).IsGreaterThan(0);

        // Save Chromium screenshots to artifacts for inspection.
        if (browserName == "chromium")
        {
            var shotsDir = Path.Combine(FindRepoRoot(), "artifacts", "screenshots");
            Directory.CreateDirectory(shotsDir);
            await page.ScreenshotAsync(new() { Path = Path.Combine(shotsDir, "avatar-docs-ocean-dark.png"), FullPage = true });
            await page.GetByTestId("theme-toggle").ClickAsync();
            await page.ScreenshotAsync(new() { Path = Path.Combine(shotsDir, "avatar-docs-ocean-light.png"), FullPage = true });
        }

        // Reset theme to Default.
        await page.GetByTestId("theme-picker").ClickAsync();
        await page.GetByRole(AriaRole.Option, new() { Name = "Default", Exact = true }).ClickAsync();

        // 9. Lifecycle navigation stability: 20 route round-trips without uncaught page errors.
        for (var i = 0; i < 20; i++)
        {
            await page.Locator("header nav").GetByRole(AriaRole.Link, new() { Name = "Overview" }).ClickAsync();
            await page.Locator("aside nav").GetByRole(AriaRole.Link, new() { Name = "Avatar", Exact = true }).ClickAsync();
        }

        await Assert.That(pageErrors.Count).IsEqualTo(0);
    }

    private static async Task<IBrowser> LaunchChromiumAsync()
    {
        var preferredChannel = Environment.GetEnvironmentVariable("PW_CHANNEL");
        if (!string.IsNullOrWhiteSpace(preferredChannel))
        {
            return await playwright!.Chromium.LaunchAsync(new() { Headless = true, Channel = preferredChannel });
        }

        foreach (var channel in new string?[] { null, "chrome", "msedge" })
        {
            try
            {
                return await playwright!.Chromium.LaunchAsync(new() { Headless = true, Channel = channel });
            }
            catch (PlaywrightException) when (channel != "msedge")
            {
            }
        }

        return await playwright!.Chromium.LaunchAsync(new() { Headless = true });
    }

    private sealed record Geometry(string? DotAriaHidden, double DotCenterX, double AvatarCenterX, double FirstAvatarX, double FirstAvatarRight, double SecondAvatarX);

    private static async Task<Geometry> GetDotAndGroupGeometryAsync(IPage page)
    {
        var avatarBox = await page.GetByTestId("avatar-dot-online").BoundingBoxAsync() ?? throw new InvalidOperationException("Missing avatar-dot-online");
        var dotLocator = page.GetByTestId("avatar-dot-online").Locator("[data-slot=avatar-dot]");
        var dotBox = await dotLocator.BoundingBoxAsync() ?? throw new InvalidOperationException("Missing avatar-dot");
        var ariaHidden = await dotLocator.GetAttributeAsync("aria-hidden");

        var groupAvatars = page.GetByTestId("avatar-group").Locator("[data-slot=avatar]");
        var first = await groupAvatars.Nth(0).BoundingBoxAsync() ?? throw new InvalidOperationException("Missing first group avatar");
        var second = await groupAvatars.Nth(1).BoundingBoxAsync() ?? throw new InvalidOperationException("Missing second group avatar");

        return new Geometry(
            ariaHidden,
            dotBox.X + dotBox.Width / 2,
            avatarBox.X + avatarBox.Width / 2,
            first.X,
            first.X + first.Width,
            second.X);
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "MaterialExpressive.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not find MaterialExpressive.slnx above " + AppContext.BaseDirectory);
    }
}

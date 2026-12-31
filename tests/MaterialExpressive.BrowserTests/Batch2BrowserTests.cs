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
public sealed class Batch2BrowserTests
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
    public async Task AllBatch2PagesRenderInteractAndRespectRtlAndThemes(string browserName)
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

        await page.GotoAsync(baseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
        var sidebar = page.Locator("aside nav");

        foreach (var title in new[] { "App Bar", "Bottom Nav", "Image", "Item", "Nav Tabs" })
        {
            await sidebar.GetByRole(AriaRole.Link, new() { Name = title, Exact = true }).WaitForAsync();
        }

        // 1. AppBar page + back button & interactive controls
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "App Bar", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "AppBar", Level = 1 }).WaitForAsync();
        await page.GetByTestId("app-bar-interactive").Locator("[data-slot=app-bar-back]").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"app-bar-back-count\"]')?.textContent?.includes('1')");

        // 2. BottomNav page + controlled selection & disabled item blocking
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Bottom Nav", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "BottomNav", Level = 1 }).WaitForAsync();
        await page.GetByTestId("bottom-nav-item-saved").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"bottom-nav-item-saved\"]')?.dataset.state === 'active'");
        await Assert.That(await page.GetByTestId("bottom-nav-item-locked").IsDisabledAsync()).IsTrue();

        // 3. Image page + real load, broken fallback, fallbackSource recovery, and interactive source switch
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Image", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Image", Level = 1 }).WaitForAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"image-loaded\"]')?.dataset.state === 'loaded'");
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"image-broken-default\"]')?.dataset.state === 'error'");
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"image-fallback-source\"]')?.dataset.state === 'loaded' && document.querySelector('[data-testid=\"image-fallback-source\"]')?.dataset.fallback === 'true'");

        await page.GetByTestId("image-src-broken").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"image-interactive\"]')?.dataset.state === 'error'");
        await page.GetByTestId("image-src-sunset").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"image-interactive\"]')?.dataset.state === 'loaded'");

        // 4. Item page + polymorphic button click
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Item", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Item", Level = 1 }).WaitForAsync();
        await page.GetByTestId("item-as-button").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"item-button-clicks\"]')?.textContent?.includes('1')");

        // 5. NavTabs page + underline/pill selection + disabled blocking + RTL & dark mode
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Nav Tabs", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "NavTabs", Level = 1 }).WaitForAsync();
        await page.GetByTestId("nav-tab-underline-deployments").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"nav-tab-underline-deployments\"]')?.dataset.state === 'active'");
        await Assert.That(await page.GetByTestId("nav-tab-underline-deployments").GetAttributeAsync("aria-current")).IsEqualTo("page");
        await Assert.That(await page.GetByTestId("nav-tab-rich-disabled").IsDisabledAsync()).IsTrue();

        await page.GetByTestId("dir-toggle").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[dir=\"rtl\"]') !== null");
        await page.GetByTestId("theme-toggle").ClickAsync();
        await Assert.That(await page.Locator(".dark").CountAsync()).IsGreaterThan(0);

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

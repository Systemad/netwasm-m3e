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
public sealed class Batch1BrowserTests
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
    public async Task AllBatch1PagesRenderInteractAndRespectRtlAndThemes(string browserName)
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

        // Sidebar lists Extra heading and all 7 Extra components.
        var sidebar = page.Locator("aside nav");
        foreach (var title in new[] { "Avatar", "Breadcrumb", "Description List", "Empty", "Progress", "Section Header", "Table" })
        {
            await sidebar.GetByRole(AriaRole.Link, new() { Name = title, Exact = true }).WaitForAsync();
        }

        // 1. Breadcrumb page
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Breadcrumb", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Breadcrumb", Level = 1 }).WaitForAsync();
        var bc = page.GetByTestId("breadcrumb-basic");
        await bc.WaitForAsync();
        await Assert.That(await bc.GetAttributeAsync("aria-label")).IsEqualTo("breadcrumb");
        await Assert.That(await bc.Locator("[aria-current=page]").CountAsync()).IsEqualTo(1);
        await Assert.That(await bc.Locator("[data-slot=breadcrumb-separator]").CountAsync()).IsGreaterThan(0);

        // 2. Description List page
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Description List", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "DescriptionList", Level = 1 }).WaitForAsync();
        await Assert.That(await page.Locator("[data-slot=description-list]").CountAsync()).IsGreaterThan(0);
        await Assert.That(await page.Locator("[data-slot=description-list-term]").CountAsync()).IsGreaterThan(0);
        await Assert.That(await page.Locator("[data-slot=description-list-details]").CountAsync()).IsGreaterThan(0);

        // 3. Empty page
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Empty", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Empty", Level = 1 }).WaitForAsync();
        await Assert.That(await page.Locator("[data-slot=empty]").CountAsync()).IsGreaterThan(0);

        // 4. Progress page
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Progress", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Progress", Level = 1 }).WaitForAsync();
        await Assert.That(await page.Locator("[role=progressbar]").CountAsync()).IsGreaterThan(0);
        await Assert.That(await page.Locator("[data-slot=progress][data-state=indeterminate]").CountAsync()).IsGreaterThan(0);

        // 5. Section Header page + interactive action & heading level
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Section Header", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "SectionHeader", Level = 1 }).WaitForAsync();
        await page.GetByTestId("section-header-add-btn").ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"section-header-count\"]')?.textContent?.includes('4')");
        await Assert.That(await page.GetByTestId("section-header-h3").Locator("h3").CountAsync()).IsEqualTo(1);

        // 6. Table page + interactive row selection + RTL & dark mode toggle
        await sidebar.GetByRole(AriaRole.Link, new() { Name = "Table", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = "Table", Level = 1 }).WaitForAsync();
        var selectableRow = page.GetByTestId("selectable-row-INV001");
        await selectableRow.ClickAsync();
        await page.WaitForFunctionAsync("() => document.querySelector('[data-testid=\"selectable-row-INV001\"]')?.dataset.state === 'selected'");
        await page.GetByTestId("clear-selection").ClickAsync();
        await page.WaitForFunctionAsync("() => !document.querySelector('[data-testid=\"selectable-row-INV001\"]')?.dataset.state");

        // Verify RTL and dark mode work cleanly across the page without errors.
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

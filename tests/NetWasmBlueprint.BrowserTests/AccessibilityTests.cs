using System.Text;
using System.Text.RegularExpressions;
using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace NetWasmBlueprint.BrowserTests;

/// <summary>
/// Runs axe-core on every NetWasmBlueprint Docs page in light and dark, LTR and RTL modes,
/// mirroring NetWasm.UI.Kit's <c>AccessibilityTests</c>. Uses <c>NWB_BASE_URL</c> (defaulting to
/// the live <c>nwui-dev</c> server at <c>http://localhost:8765</c>) so no slow Release publish is needed.
/// </summary>
[NotInParallel]
public sealed class AccessibilityTests
{
    private static readonly string[] Pages =
    [
        "/",
        "/themes",
        "/appbar",
        "/aspectratio",
        "/banner",
        "/bottomnav",
        "/bpavatar",
        "/bpprogress",
        "/bpspinner",
        "/bptoggle",
        "/buttongroup",
        "/chip",
        "/descriptionlist",
        "/highlighter",
        "/image",
        "/item",
        "/marker",
        "/navtabs",
        "/notificationbadge",
        "/rating",
        "/scrollarea",
        "/sectionheader",
        "/segmentedcontrol",
        "/slider",
        "/stat",
        "/stepper",
        "/textlink",
        "/timeinput",
        "/timeline",
        "/typography",
    ];

    private static readonly Regex DarkClass = new(@"(^|\s)dark(\s|$)");

    [Test]
    public async Task AllDocsPagesHaveNoAxeViolationsInLightAndDarkAndRtl()
    {
        var baseUrl = Environment.GetEnvironmentVariable("NWB_BASE_URL") ?? "http://localhost:8765";
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await LaunchChromiumAsync(playwright);
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();

        var failures = new List<string>();

        foreach (var path in Pages)
        {
            foreach (var (theme, dir) in new[] { ("light", "ltr"), ("dark", "ltr"), ("light", "rtl") })
            {
                await page.GotoAsync(baseUrl.TrimEnd('/') + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
                await page.Locator("#app > div").First.WaitForAsync();
                await page.AddStyleTagAsync(new() { Content = "*, *::before, *::after { transition: none !important; }" });

                var root = page.Locator("#app > div").First;
                if (theme == "dark")
                {
                    await page.GetByTestId("theme-toggle").ClickAsync();
                    await Assertions.Expect(root).ToHaveClassAsync(DarkClass);
                }

                if (dir == "rtl")
                {
                    await page.GetByTestId("dir-toggle").ClickAsync();
                    await Assertions.Expect(root).ToHaveAttributeAsync("dir", "rtl");
                }

                var result = await page.RunAxe();
                if (result.Violations.Length > 0)
                {
                    failures.Add(Describe(path, theme, dir, result.Violations));
                }
            }
        }

        await Assert.That(failures.Count).IsEqualTo(0).Because(string.Join(Environment.NewLine + Environment.NewLine, failures));
    }

    [Test]
    public async Task LiveExamplesRenderAndKeepStableControlGeometry()
    {
        var url = (Environment.GetEnvironmentVariable("NWB_BASE_URL") ?? "http://localhost:8765").TrimEnd('/');
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await LaunchChromiumAsync(playwright);
        var page = await browser.NewPageAsync();
        page.SetDefaultTimeout(6000);
        foreach (var (path, slot) in new[] { ("/marker", "marker"), ("/stat", "stat"), ("/highlighter", "highlighter-match"), ("/textlink", "link"), ("/banner", "banner"), ("/segmentedcontrol", "segmented-control") })
        {
            await page.GotoAsync(url + path);
            await page.Locator($"[data-slot={slot}]").First.WaitForAsync();
        }

        var week = page.GetByRole(AriaRole.Radio, new() { Name = "Week" });
        await week.FocusAsync();
        await week.PressAsync("ArrowRight");
        await Assertions.Expect(page.GetByRole(AriaRole.Radio, new() { Name = "Month" })).ToHaveAttributeAsync("aria-checked", "true");

        await page.GotoAsync(url + "/bpprogress");
        var sweep = page.GetByTestId("progress-indeterminate").Locator("[data-slot=progress-indicator]");
        await Assertions.Expect(sweep).ToHaveCSSAsync("animation-iteration-count", "infinite");
        await Assert.That(await sweep.EvaluateAsync<int>("el => el.getAnimations().length")).IsEqualTo(1);
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(sweep).ToHaveCSSAsync("animation-name", "none");
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.NoPreference });

        // Verify mobile sidebar sheet opens and navigates on narrow viewports.
        await page.SetViewportSizeAsync(390, 844);
        await page.GotoAsync(url + "/");
        await page.GetByTestId("mobile-nav").ClickAsync();
        var mobileNav = page.Locator("nav[aria-label='Mobile navigation']");
        await Assertions.Expect(mobileNav).ToBeVisibleAsync();
        await mobileNav.GetByRole(AriaRole.Link, new() { Name = "SegmentedControl" }).ClickAsync();
        await Assertions.Expect(page).ToHaveURLAsync(url + "/segmentedcontrol");
        await page.SetViewportSizeAsync(1280, 900);

        await page.GotoAsync(url + "/scrollarea");
        var vertical = page.GetByTestId("scroll-area-orientation-vertical");
        var before = await vertical.EvaluateAsync<double>("el => el.getBoundingClientRect().width");
        await page.GetByTestId("scroll-area-orientation-both").ClickAsync();
        await Assert.That(await vertical.EvaluateAsync<double>("el => el.getBoundingClientRect().width")).IsEqualTo(before);
        await Assert.That(await vertical.EvaluateAsync<string>("el => getComputedStyle(el).transitionProperty")).IsNotEqualTo("all");

        await page.GotoAsync(url + "/buttongroup");
        var buttons = page.GetByTestId("horizontal-button-group").Locator("button");
        await buttons.First.WaitForAsync();
        const string widths = "nodes => nodes.map(n => n.getBoundingClientRect().width).join(',')";
        var initial = await buttons.EvaluateAllAsync<string>(widths);
        foreach (var index in new[] { 1, 2, 0 })
        {
            await buttons.Nth(index).ClickAsync();
            await Assertions.Expect(buttons.Nth(index)).ToHaveClassAsync(new Regex(@"\bbg-primary\b"));
            await Assert.That(await buttons.EvaluateAllAsync<string>(widths)).IsEqualTo(initial);
            var transition = await buttons.Nth(index).EvaluateAsync<string>("n => getComputedStyle(n).transitionProperty");
            await Assert.That(transition).IsNotEqualTo("all");
        }
    }

    private static string Describe(string path, string theme, string dir, AxeResultItem[] violations)
    {
        var text = new StringBuilder($"axe found {violations.Length} violation(s) on {path} ({theme}, {dir}):");
        foreach (var v in violations)
        {
            text.AppendLine().Append($"- {v.Id} ({v.Impact}): {v.Help} {v.HelpUrl}");
            foreach (var node in v.Nodes)
            {
                var checks = node.Any.Concat(node.All).Concat(node.None).Select(c => c.Message);
                text.AppendLine().Append($"    {node.Target}: {string.Join("; ", checks)}");
            }
        }

        return text.ToString();
    }

    private static async Task<IBrowser> LaunchChromiumAsync(IPlaywright playwright)
    {
        var preferredChannel = Environment.GetEnvironmentVariable("PW_CHANNEL");
        if (!string.IsNullOrWhiteSpace(preferredChannel))
        {
            return await playwright.Chromium.LaunchAsync(new() { Headless = true, Channel = preferredChannel });
        }

        foreach (var channel in new string?[] { null, "chrome", "msedge" })
        {
            try
            {
                return await playwright.Chromium.LaunchAsync(new() { Headless = true, Channel = channel });
            }
            catch (PlaywrightException) when (channel != "msedge")
            {
            }
        }

        return await playwright.Chromium.LaunchAsync(new() { Headless = true });
    }
}

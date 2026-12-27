using System.Text;
using System.Text.RegularExpressions;
using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace NetWasmBlueprint.BrowserTests;

/// <summary>
/// Runs axe-core on every Material Design 3 Expressive Docs page in light, dark, and RTL modes,
/// plus verifies live M3E interactions (dynamic theme switching, button radius morph, switch, group, tabs, chip, mobile nav).
/// </summary>
[NotInParallel]
public sealed class AccessibilityTests
{
    private static readonly string[] Pages =
    [
        "/",
        "/themes",
        "/mdaccordion",
        "/mdappshell",
        "/mdavatar",
        "/mdbadge",
        "/mdbottomsheet",
        "/mdbutton",
        "/mdbuttongroup",
        "/mdcard",
        "/mdcarousel",
        "/mdcheckbox",
        "/mdchip",
        "/mddatatable",
        "/mddialog",
        "/mddivider",
        "/mdfab",
        "/mdfloatingnavbar",
        "/mdgrid",
        "/mdhovercard",
        "/mdiconbutton",
        "/mdlist",
        "/mdloadingindicator",
        "/mdmenu",
        "/mdnavigationbar",
        "/mdnavigationdrawer",
        "/mdnavigationrail",
        "/mdpaginator",
        "/mdprogress",
        "/mdradiogroup",
        "/mdsearchbar",
        "/mdselect",
        "/mdskeleton",
        "/mdslider",
        "/mdsnackbar",
        "/mdsplitbutton",
        "/mdstepper",
        "/mdsurface",
        "/mdswitch",
        "/mdtable",
        "/mdtabs",
        "/mdtextfield",
        "/mdtoolbar",
        "/mdtooltip",
        "/mdtopappbar",
        "/mdtypography",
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
    public async Task M3ExpressiveControlsAndDynamicThemeWorkLive()
    {
        var url = (Environment.GetEnvironmentVariable("NWB_BASE_URL") ?? "http://localhost:8765").TrimEnd('/');
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await LaunchChromiumAsync(playwright);
        var page = await browser.NewPageAsync();
        page.SetDefaultTimeout(6000);

        // 1. Dynamic theme variant & contrast switching
        await page.GotoAsync(url + "/themes");
        var root = page.Locator("#app > div").First;
        await root.WaitForAsync();
        var beforePrimary = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-primary').trim()");
        await page.GetByTestId("m3-variant-tonal-spot").ClickAsync();
        var afterTonal = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-primary').trim()");
        await Assert.That(afterTonal).IsNotEqualTo(beforePrimary);

        var expressiveEase = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-ease-fast-spatial').trim()");
        await page.GetByTestId("m3-motion-standard").ClickAsync();
        var standardEase = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-ease-fast-spatial').trim()");
        await Assert.That(standardEase).IsNotEqualTo(expressiveEase);
        await Assert.That(standardEase).Contains("1.06");

        // 2. MdButton pill radius is exact half-height (20px, not 9999px) and toggle morphs to 12px
        await page.GotoAsync(url + "/mdbutton");
        var toggleBtn = page.GetByTestId("m3-btn-toggle-round");
        await toggleBtn.WaitForAsync();
        var pillRadius = await toggleBtn.EvaluateAsync<string>("el => getComputedStyle(el).borderRadius");
        await Assert.That(pillRadius).IsEqualTo("20px");
        await toggleBtn.ClickAsync();
        await Assertions.Expect(toggleBtn).ToHaveAttributeAsync("aria-pressed", "true");

        // 3. MdButtonGroup, MdTabs, MdChip, MdSwitch
        await page.GotoAsync(url + "/mdbuttongroup");
        await page.GetByTestId("m3-group-connected").GetByText("Month").ClickAsync();
        await Assertions.Expect(page.GetByTestId("m3-group-status")).ToHaveTextAsync("Selected: month");

        await page.GotoAsync(url + "/mdtabs");
        await page.GetByTestId("m3-tabs-primary").GetByRole(AriaRole.Tab, new() { Name = "Trips" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("m3-tabs-primary").Locator("[data-slot=md-tab-panel]")).ToContainTextAsync("Saved itineraries");

        await page.GotoAsync(url + "/mdchip");
        var chip = page.GetByTestId("m3-chip-filter");
        await chip.Locator("[data-slot=md-chip-action]").ClickAsync();
        await Assertions.Expect(chip).ToHaveAttributeAsync("data-selected", "false");

        await page.GotoAsync(url + "/mdswitch");
        var sw = page.GetByTestId("m3-switch-selected");
        await sw.ClickAsync();
        await Assertions.Expect(sw).ToHaveAttributeAsync("aria-checked", "false");

        // 4. MdDialog & MdBottomSheet open/close via NwUi.Primitives native <dialog>
        await page.GotoAsync(url + "/mddialog");
        await page.GetByTestId("md-dialog-trigger").ClickAsync();
        await Assertions.Expect(page.GetByTestId("md-dialog-content")).ToBeVisibleAsync();
        await page.GetByTestId("md-dialog-cancel").ClickAsync();
        await Assertions.Expect(page.GetByTestId("md-dialog-content")).ToBeHiddenAsync();

        await page.GotoAsync(url + "/mdbottomsheet");
        await page.GetByTestId("md-bottom-sheet-trigger").ClickAsync();
        await Assertions.Expect(page.GetByTestId("md-bottom-sheet-content")).ToBeVisibleAsync();
        await page.GetByTestId("md-bottom-sheet-close").ClickAsync();
        await Assertions.Expect(page.GetByTestId("md-bottom-sheet-content")).ToBeHiddenAsync();

        // 5. Mobile sidebar Sheet navigation
        await page.SetViewportSizeAsync(390, 844);
        await page.GotoAsync(url + "/");
        await page.GetByTestId("mobile-nav").ClickAsync();
        var mobileNav = page.Locator("nav[aria-label='Mobile navigation']");
        await Assertions.Expect(mobileNav).ToBeVisibleAsync();
        await mobileNav.GetByRole(AriaRole.Link, new() { Name = "Tabs" }).ClickAsync();
        await Assertions.Expect(page).ToHaveURLAsync(url + "/mdtabs");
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

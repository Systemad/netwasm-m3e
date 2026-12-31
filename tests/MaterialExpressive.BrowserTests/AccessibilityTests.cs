using System.Text;
using System.Text.RegularExpressions;
using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace MaterialExpressive.BrowserTests;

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
        "/agents",
        "/mdaccordion",
        "/mdalert",
        "/mdalertdialog",
        "/mdappshell",
        "/mdavatar",
        "/mdbadge",
        "/mdbottomsheet",
        "/mdbox",
        "/mdbreadcrumb",
        "/mdbutton",
        "/mdbuttongroup",
        "/mdcard",
        "/mdcarousel",
        "/mdcenter",
        "/mdcheckbox",
        "/mdchip",
        "/mdcollapsible",
        "/mddatatable",
        "/mddialog",
        "/mddivider",
        "/mdfab",
        "/mdfloatingnavbar",
        "/mdgrid",
        "/mdhovercard",
        "/mdiconbutton",
        "/mdlabel",
        "/mdlist",
        "/mdloadingindicator",
        "/mdmenu",
        "/mdnavigationbar",
        "/mdnavigationdrawer",
        "/mdnavigationrail",
        "/mdpaginator",
        "/mdpopover",
        "/mdprogress",
        "/mdradiogroup",
        "/mdsearchbar",
        "/mdselect",
        "/mdskeleton",
        "/mdslider",
        "/mdsnackbar",
        "/mdsplitbutton",
        "/mdstack",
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
        "/mdwrap",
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
            await page.GotoAsync(baseUrl.TrimEnd('/') + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("#app > div").First.WaitForAsync();
            await page.AddStyleTagAsync(new() { Content = "*, *::before, *::after { transition: none !important; animation: none !important; }" });

            var root = page.Locator("#app > div").First;
            var themeToggle = page.GetByTestId("theme-toggle");
            var dirToggle = page.GetByTestId("dir-toggle");

            foreach (var (theme, dir) in new[] { ("light", "ltr"), ("dark", "ltr"), ("light", "rtl") })
            {
                var isDark = await themeToggle.GetAttributeAsync("aria-pressed") == "true";
                if ((theme == "dark") != isDark)
                {
                    await themeToggle.ClickAsync();
                }
                if (theme == "dark")
                    await Assertions.Expect(root).ToHaveClassAsync(DarkClass);
                else
                    await Assertions.Expect(root).Not.ToHaveClassAsync(DarkClass);

                var isRtl = await dirToggle.GetAttributeAsync("aria-pressed") == "true";
                if ((dir == "rtl") != isRtl)
                {
                    await dirToggle.ClickAsync();
                }
                await Assertions.Expect(root).ToHaveAttributeAsync("dir", dir);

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
        await page.GetByTestId("m3-variant-monochrome").ClickAsync();
        var afterMonochrome = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-primary').trim()");
        await Assert.That(afterMonochrome).IsNotEqualTo(beforePrimary);

        var expressiveEase = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-ease-fast-spatial').trim()");
        await page.GetByTestId("m3-motion-standard").ClickAsync();
        var standardEase = await root.EvaluateAsync<string>("el => getComputedStyle(el).getPropertyValue('--m3-ease-fast-spatial').trim()");
        await Assert.That(standardEase).IsNotEqualTo(expressiveEase);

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

    [Test]
    public async Task MobileDataTablesScrollInsideTheirOwnViewport()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await LaunchChromiumAsync(playwright);
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 390, Height = 844 }, HasTouch = true });
        var url = Environment.GetEnvironmentVariable("NWB_BASE_URL") ?? "http://localhost:8765";
        await page.GotoAsync(url.TrimEnd('/') + "/mddatatable");
        var tables = page.Locator("[data-slot=md-data-table-viewport]");
        await Assertions.Expect(tables).ToHaveCountAsync(3);
        foreach (var viewport in await tables.AllAsync())
        {
            await Assert.That(await viewport.EvaluateAsync<bool>("""
                el => {
                    el.scrollLeft = el.scrollWidth;
                    return el.scrollLeft > 0 &&
                        el.getBoundingClientRect().right <= innerWidth + 1 &&
                        [...el.querySelectorAll('th')].every(th => th.scrollWidth <= th.clientWidth + 1);
                }
                """)).IsTrue();
        }
    }

    [Test]
    public async Task TeamTableTemplates()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await LaunchChromiumAsync(playwright);
        var page = await browser.NewPageAsync();
        var url = Environment.GetEnvironmentVariable("NWB_BASE_URL") ?? "http://localhost:8765";
        await page.GotoAsync(url.TrimEnd('/') + "/mddatatable");
        var table = page.GetByTestId("md-data-table");
        await table.Locator("td").First.WaitForAsync();
        foreach (var first in new[] { "th:first-child", "td:first-child" })
            await Assertions.Expect(page.Locator($"[data-slot=md-data-table] table {first}:not(.text-start):not([colspan])")).ToHaveCountAsync(0);
        foreach (var column in new[] { 2, 3, 4 })
        {
            var offset = await table.EvaluateAsync<double>("""
                (root, i) => {
                    const mid = el => {
                        const range = document.createRange();
                        range.selectNodeContents(el);
                        const rect = range.getBoundingClientRect();
                        return rect.x + rect.width / 2;
                    };
                    const label = root.querySelector('th:nth-child(' + i + ') span');
                    return Math.abs(mid(label) - mid(root.querySelector('tbody td:nth-child(' + i + ')')));
                }
                """, column);
            await Assert.That(offset).IsLessThan(1.0);
        }
        var team = page.GetByTestId("team-table");
        await Assertions.Expect(team.Locator("td:nth-child(2) button")).ToHaveCountAsync(0);
        var rows = team.Locator("[data-slot=md-data-table-row]");
        await Assertions.Expect(rows).ToHaveCountAsync(3);
        await team.Locator("[data-column=projects]").ClickAsync();
        await Assertions.Expect(rows.First).ToContainTextAsync("James Smith");
        await team.GetByPlaceholder("Search team").FillAsync("north.example");
        await Assertions.Expect(rows).ToHaveCountAsync(2);
        await team.GetByRole(AriaRole.Button, new() { Name = "Actions for Sarah Wilson" }).ClickAsync();
        var menu = page.GetByRole(AriaRole.Menu);
        await Assertions.Expect(menu).ToBeVisibleAsync();
        await Assert.That(await menu.EvaluateAsync<int>("el => el.offsetWidth")).IsLessThan(176);
        await page.GetByRole(AriaRole.Menuitem, new() { Name = "Show email" }).ClickAsync();
        await Assertions.Expect(team.GetByRole(AriaRole.Status)).ToHaveTextAsync("sarah@north.example");
        var result = await page.RunAxe();
        await Assert.That(result.Violations.Length).IsEqualTo(0).Because(Describe("/mddatatable", "light", "ltr", result.Violations));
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

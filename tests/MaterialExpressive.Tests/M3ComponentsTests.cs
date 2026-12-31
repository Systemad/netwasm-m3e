using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class M3ComponentsTests
{
    [Test]
    public async Task MdThemeGeneratesAllNineVariantsThreeContrastsAndHexParsing()
    {
        await Assert.That(MdTheme.TryHexToHueChroma("#6750A4", out var hue, out var chroma)).IsTrue();
        await Assert.That(hue).IsGreaterThanOrEqualTo(0);
        await Assert.That(chroma).IsGreaterThan(0);

        foreach (var variant in MdTheme.Variants)
        {
            foreach (var contrast in MdTheme.Contrasts)
            {
                var light = MdTheme.ToStyle(hue, chroma, dark: false, variant: variant, contrast: contrast);
                var dark = MdTheme.ToStyle(hue, chroma, dark: true, variant: variant, contrast: contrast);
                await Assert.That(light).Contains("--m3-primary:");
                await Assert.That(light).Contains("--m3-surface-container-highest:");
                await Assert.That(dark).Contains("--m3-primary:");
                await Assert.That(light).IsNotEqualTo(dark);
            }
        }

        // Expressive and tonal-spot must produce distinct palettes from the same seed.
        var tonal = MdTheme.ToStyle(255, 150, dark: false, variant: "tonal-spot");
        var expressive = MdTheme.ToStyle(255, 150, dark: false, variant: "expressive");
        var mono = MdTheme.ToStyle(255, 150, dark: false, variant: "monochrome");
        await Assert.That(expressive).IsNotEqualTo(tonal);
        await Assert.That(mono).IsNotEqualTo(tonal);
    }

    [Test]
    public async Task MdButtonSupportsVariantsSizesShapeMorphAndToggle()
    {
        var selected = new Signal<bool>(false);
        var clicks = 0;

        using var view = TestRenderer.Render(new MdButton
        {
            Variant = "tonal",
            Size = "md",
            Shape = "round",
            Toggle = true,
            Selected = selected,
            OnSelectedChange = _ => clicks++,
            ChildContent = new Slot("Favorite"),
        });

        var btn = view.Find("[data-slot=md-button]");
        await Assert.That(btn.GetAttribute("data-variant")).IsEqualTo("tonal");
        await Assert.That(btn.GetAttribute("data-size")).IsEqualTo("md");
        await Assert.That(btn.GetAttribute("aria-pressed")).IsEqualTo("false");
        await Assert.That(btn.GetAttribute("class")).Contains("rounded-[28px]");

        view.Click(btn);
        await Assert.That(selected.Value).IsTrue();
        await Assert.That(clicks).IsEqualTo(1);
        await Assert.That(btn.GetAttribute("aria-pressed")).IsEqualTo("true");
        await Assert.That(btn.GetAttribute("class")).Contains("rounded-m3-lg");
    }

    [Test]
    public async Task MdSwitchTogglesStateIconsAndRespectsDisabled()
    {
        var isChecked = new Signal<bool>(false);
        var disabled = new Signal<bool>(false);
        var changes = 0;

        using var view = TestRenderer.Render(new MdSwitch
        {
            Checked = isChecked,
            Disabled = disabled,
            Icons = "both",
            OnCheckedChange = _ => changes++,
            Attributes = [Attr("aria-label", "Dynamic color")],
        });

        var sw = view.Find("[data-slot=md-switch]");
        await Assert.That(sw.Tag).IsEqualTo("input");
        await Assert.That(sw.GetAttribute("type")).IsEqualTo("checkbox");
        await Assert.That(sw.GetAttribute("role")).IsEqualTo("switch");
        await Assert.That(sw.GetAttribute("aria-checked")).IsEqualTo("false");
        await Assert.That(sw.GetAttribute("data-state")).IsEqualTo("unchecked");

        view.Dispatch(sw, new DomEvent("change", isChecked: true));
        await Assert.That(isChecked.Value).IsTrue();
        await Assert.That(changes).IsEqualTo(1);
        await Assert.That(sw.GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(sw.GetAttribute("data-state")).IsEqualTo("checked");

        disabled.Value = true;
        view.Dispatch(sw, new DomEvent("change", isChecked: false));
        await Assert.That(isChecked.Value).IsTrue();
        await Assert.That(changes).IsEqualTo(1);
    }

    [Test]
    public async Task MdCardRendersElevatedFilledAndOutlinedVariants()
    {
        foreach (var (variant, expectedClass) in new[]
        {
            ("elevated", "bg-m3-surface-container-low"),
            ("filled", "bg-m3-surface-container-highest"),
            ("outlined", "border-m3-outline-variant"),
        })
        {
            using var view = TestRenderer.Render(new MdCard
            {
                Variant = variant,
                Shape = "lg",
                ChildContent = new Slot("Card body"),
            });

            var card = view.Find("[data-slot=md-card]");
            await Assert.That(card.GetAttribute("data-variant")).IsEqualTo(variant);
            await Assert.That(card.GetAttribute("class")).Contains(expectedClass);
            await Assert.That(card.GetAttribute("class")).Contains("rounded-m3-lg");
        }
    }

    [Test]
    public async Task MdButtonGroupSelectsItemsAndEmitsShapeMorphClasses()
    {
        var value = new Signal<string?>("day");
        using var view = TestRenderer.Render(new MdButtonGroup
        {
            Value = value,
            ChildContent = new Slot(() => Spread(
                new MdButtonGroupItem { Value = "day", ChildContent = new Slot("Day") },
                new MdButtonGroupItem { Value = "week", ChildContent = new Slot("Week") })),
        });

        var items = view.FindAll("[data-slot=md-button-group-item]");
        await Assert.That(items[0].GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(items[1].GetAttribute("aria-checked")).IsEqualTo("false");

        view.Click(items[1]);
        await Assert.That(value.Value).IsEqualTo("week");
        await Assert.That(items[1].GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(items[1].GetAttribute("class")).Contains("rounded-[20px]");
    }

    [Test]
    public async Task MdTabsSwitchesActiveTabAndPanel()
    {
        var value = new Signal<string?>("a");
        using var view = TestRenderer.Render(new MdTabs
        {
            Value = value,
            ChildContent = new Slot(() => Spread(
                new MdTabsList
                {
                    ChildContent = new Slot(() => Spread(
                        new MdTab { Value = "a", ChildContent = new Slot("Tab A") },
                        new MdTab { Value = "b", ChildContent = new Slot("Tab B") })),
                },
                new MdTabPanel { Value = "a", ChildContent = new Slot("Panel A") },
                new MdTabPanel { Value = "b", ChildContent = new Slot("Panel B") })),
        });

        var panels = view.FindAll("[data-slot=md-tab-panel]");
        await Assert.That(panels[0].GetAttribute("hidden")).IsNull();
        await Assert.That(panels[1].GetAttribute("hidden")).IsNotNull();
        var tabs = view.FindAll("[data-slot=md-tab]");
        await Assert.That(tabs[0].GetAttribute("aria-controls")).IsEqualTo(panels[0].GetAttribute("id"));
        view.Click(tabs[1]);
        await Assert.That(value.Value).IsEqualTo("b");
        await Assert.That(panels[0].GetAttribute("hidden")).IsNotNull();
        await Assert.That(panels[1].GetAttribute("hidden")).IsNull();
        // Roving arrow-key navigation from NwUi.Primitives.Tabs:
        view.KeyDown(tabs[1], "ArrowLeft");
        await Assert.That(value.Value).IsEqualTo("a");
    }

    [Test]
    public async Task MdBadgeAndMdChipRenderExpectedSemantics()
    {
        using var badgeView = TestRenderer.Render(new MdBadge { Count = 1500, Max = 999 });
        var badge = badgeView.Find("[data-slot=md-badge]");
        await Assert.That(badge.Text).IsEqualTo("999+");
        await Assert.That(badge.GetAttribute("aria-label")).IsEqualTo("1500 notifications");
        badgeView.Dispose();

        var selected = new Signal<bool>(false);
        var dismissed = 0;
        using var chipView = TestRenderer.Render(new MdChip
        {
            Variant = "filter",
            Selected = selected,
            Dismissible = true,
            OnDismiss = () => dismissed++,
            ChildContent = new Slot("Wi-Fi"),
        });

        chipView.Click(chipView.Find("[data-slot=md-chip-action]"));
        await Assert.That(selected.Value).IsTrue();
        chipView.Click(chipView.Find("[data-slot=md-chip-dismiss]"));
        await Assert.That(dismissed).IsEqualTo(1);
    }
}

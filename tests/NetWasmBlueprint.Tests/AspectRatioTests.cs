using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class AspectRatioTests
{
    [Test]
    public async Task DefaultAspectRatioRendersVideoPresetAndNormalizesUnknownPreset()
    {
        using var view = TestRenderer.Render(new AspectRatio
        {
            Preset = "unsupported",
            ChildContent = new Slot(() => Div(Attr("data-testid", "media-child"), Text("Preview"))),
        });

        var root = view.Find("[data-slot=aspect-ratio]");
        var child = view.Find("[data-testid=media-child]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("video");
        await Assert.That(root.GetAttribute("class")).Contains("relative w-full");
        await Assert.That(root.GetAttribute("class")).Contains("aspect-video");
        await Assert.That(root.GetAttribute("style")).IsNull();
        await Assert.That(child.Text).IsEqualTo("Preview");
    }

    [Test]
    public async Task AllPresetVariantsEmitExpectedTailwindClassesAndDataRatio()
    {
        var cases = new (string Preset, string ExpectedClass)[]
        {
            ("square", "aspect-square"),
            ("video", "aspect-video"),
            ("4/3", "aspect-[4/3]"),
            ("3/2", "aspect-[3/2]"),
            ("16/10", "aspect-[16/10]"),
            ("21/9", "aspect-[21/9]"),
            ("portrait", "aspect-[3/4]"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new AspectRatio
            {
                Preset = item.Preset,
                ChildContent = new Slot(item.Preset),
            });

            var root = view.Find("[data-slot=aspect-ratio]");
            await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo(item.Preset);
            await Assert.That(root.GetAttribute("class")).Contains(item.ExpectedClass);
            await Assert.That(root.GetAttribute("style")).IsNull();
        }
    }

    [Test]
    public async Task NumericRatioOverridesPresetViaInlineStyleAndFormatsWithoutCultureInfo()
    {
        var cases = new (double Ratio, string ExpectedFormatted)[]
        {
            (16.0 / 9.0, "1.7778"),
            (4.0 / 3.0, "1.3333"),
            (1.0, "1"),
            (2.35, "2.35"),
            (0.75, "0.75"),
            (1.05, "1.05"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new AspectRatio
            {
                Preset = "square",
                Ratio = item.Ratio,
                ChildContent = new Slot("Media"),
            });

            var root = view.Find("[data-slot=aspect-ratio]");
            await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo(item.ExpectedFormatted);
            await Assert.That(root.GetAttribute("style")).IsEqualTo("aspect-ratio: " + item.ExpectedFormatted);
        }
    }

    [Test]
    public async Task InvalidNumericRatiosFallBackToPresetWithoutInlineStyle()
    {
        var invalidValues = new[] { 0.0, -1.5, double.NaN, double.PositiveInfinity, double.NegativeInfinity };

        foreach (var invalid in invalidValues)
        {
            using var view = TestRenderer.Render(new AspectRatio
            {
                Preset = "4/3",
                Ratio = invalid,
                ChildContent = new Slot("Fallback"),
            });

            var root = view.Find("[data-slot=aspect-ratio]");
            await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("4/3");
            await Assert.That(root.GetAttribute("style")).IsNull();
            await Assert.That(root.GetAttribute("class")).Contains("aspect-[4/3]");
        }
    }

    [Test]
    public async Task CallerAttributesAndReactivePropsUpdatePresetAndRatio()
    {
        var preset = new Signal<string>("square");
        var ratio = new Signal<double?>(null);

        using var view = TestRenderer.Render(new AspectRatio
        {
            Preset = preset,
            Ratio = ratio,
            Attributes = [Class("overflow-hidden rounded-lg"), Attr("data-testid", "hero-ratio"), Attr("aria-label", "Hero banner")],
            ChildContent = new Slot("Hero"),
        });

        var root = view.Find("[data-testid=hero-ratio]");

        await Assert.That(root.GetAttribute("aria-label")).IsEqualTo("Hero banner");
        await Assert.That(root.GetAttribute("class")).Contains("overflow-hidden rounded-lg");
        await Assert.That(root.GetAttribute("class")).Contains("aspect-square");
        await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("square");
        await Assert.That(root.GetAttribute("style")).IsNull();

        preset.Value = "21/9";
        await Assert.That(root.GetAttribute("class")).Contains("aspect-[21/9]");
        await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("21/9");

        ratio.Value = 2.5;
        await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("2.5");
        await Assert.That(root.GetAttribute("style")).IsEqualTo("aspect-ratio: 2.5");

        ratio.Value = null;
        await Assert.That(root.GetAttribute("data-ratio")).IsEqualTo("21/9");
        await Assert.That(root.GetAttribute("style")).IsNull();
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        using var view = TestRenderer.Render(new ToggleHost(visible, () => new AspectRatio
        {
            Preset = "16/10",
            ChildContent = new Slot("Cycle frame"),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=aspect-ratio]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=aspect-ratio]").Text).IsEqualTo("Cycle frame");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=aspect-ratio]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}

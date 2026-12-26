using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class SliderTests
{
    [Test]
    public async Task DefaultSliderRendersAccessibleRangeInputAndVisualTrack()
    {
        using var view = TestRenderer.Render(new Slider());

        var root = view.Find("[data-slot=slider]");
        var track = view.Find("[data-slot=slider-track]");
        var range = view.Find("[data-slot=slider-range]");
        var input = view.Find("[data-slot=slider-input]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(root.GetAttribute("data-disabled")).IsNull();

        await Assert.That(track.GetAttribute("class")).Contains("h-1.5");
        await Assert.That(range.GetAttribute("class")).Contains("bg-primary");
        await Assert.That(range.GetAttribute("style")).IsEqualTo("width: 0%");

        await Assert.That(input.Tag).IsEqualTo("input");
        await Assert.That(input.GetAttribute("type")).IsEqualTo("range");
        await Assert.That(input.GetAttribute("min")).IsEqualTo("0");
        await Assert.That(input.GetAttribute("max")).IsEqualTo("100");
        await Assert.That(input.GetAttribute("step")).IsEqualTo("1");
        await Assert.That(input.GetAttribute("aria-valuemin")).IsEqualTo("0");
        await Assert.That(input.GetAttribute("aria-valuemax")).IsEqualTo("100");
        await Assert.That(input.GetAttribute("aria-valuenow")).IsEqualTo("0");
        await Assert.That(input.Value).IsEqualTo("0");
        await Assert.That(view.FindAll("[data-slot=slider-value]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SizeVariantsAndUnknownFallbackEmitExpectedClasses()
    {
        var cases = new (string Input, string Normalized, string TrackHeight)[]
        {
            ("sm", "sm", "h-1"),
            ("default", "default", "h-1.5"),
            ("lg", "lg", "h-2"),
            ("xl", "default", "h-1.5"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new Slider
            {
                Size = item.Input,
                DefaultValue = 50,
            });

            var root = view.Find("[data-slot=slider]");
            var track = view.Find("[data-slot=slider-track]");
            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(track.GetAttribute("class")).Contains(item.TrackHeight);
        }
    }

    [Test]
    public async Task InvariantNumberParsingAndFormattingHandleEdgeCasesWithoutCultureInfo()
    {
        await Assert.That(Slider.TryParseInvariantDouble("42", out var v1)).IsTrue();
        await Assert.That(v1).IsEqualTo(42.0);

        await Assert.That(Slider.TryParseInvariantDouble(" -12.5 ", out var v2)).IsTrue();
        await Assert.That(v2).IsEqualTo(-12.5);

        await Assert.That(Slider.TryParseInvariantDouble(".25", out var v3)).IsTrue();
        await Assert.That(v3).IsEqualTo(0.25);

        await Assert.That(Slider.TryParseInvariantDouble("2.5e-1", out var v4)).IsTrue();
        await Assert.That(v4).IsEqualTo(0.25);

        await Assert.That(Slider.TryParseInvariantDouble("", out _)).IsFalse();
        await Assert.That(Slider.TryParseInvariantDouble("abc", out _)).IsFalse();
        await Assert.That(Slider.TryParseInvariantDouble("1.2.3", out _)).IsFalse();
        await Assert.That(Slider.TryParseInvariantDouble("-", out _)).IsFalse();

        await Assert.That(Slider.FormatNumber(0)).IsEqualTo("0");
        await Assert.That(Slider.FormatNumber(-0.0)).IsEqualTo("0");
        await Assert.That(Slider.FormatNumber(50)).IsEqualTo("50");
        await Assert.That(Slider.FormatNumber(-3.25)).IsEqualTo("-3.25");
        await Assert.That(Slider.FormatNumber(0.05)).IsEqualTo("0.05");
        await Assert.That(Slider.FormatNumber(double.NaN)).IsEqualTo("0");
    }

    [Test]
    public async Task UncontrolledAndControlledInputUpdateRangeWidthAndReadout()
    {
        var value = new Signal<double>(2.5);
        var showValue = new Signal<bool>(true);
        var changes = new List<double>();

        using var view = TestRenderer.Render(new Slider
        {
            Value = value,
            Min = -10.0,
            Max = 10.0,
            Step = 0.5,
            ShowValue = showValue,
            OnValueChange = v => changes.Add(v),
            AriaLabel = "Temperature offset",
        });

        var input = view.Find("[data-slot=slider-input]");
        var range = view.Find("[data-slot=slider-range]");

        await Assert.That(input.GetAttribute("aria-label")).IsEqualTo("Temperature offset");
        await Assert.That(input.Value).IsEqualTo("2.5");
        await Assert.That(range.GetAttribute("style")).IsEqualTo("width: 62.5%");
        await Assert.That(view.Find("[data-slot=slider-value]").Text).IsEqualTo("2.5");

        // User input updates signal, range bar, readout, and invokes OnValueChange once.
        view.Input(input, "-5");
        await Assert.That(value.Value).IsEqualTo(-5.0);
        await Assert.That(range.GetAttribute("style")).IsEqualTo("width: 25%");
        await Assert.That(view.Find("[data-slot=slider-value]").Text).IsEqualTo("-5");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo(-5.0);

        // Duplicate change with same value does not re-fire OnValueChange.
        view.Change(input, "-5");
        await Assert.That(changes.Count).IsEqualTo(1);

        // Out-of-range values clamp to [Min, Max].
        view.Input(input, "999");
        await Assert.That(value.Value).IsEqualTo(10.0);
        await Assert.That(range.GetAttribute("style")).IsEqualTo("width: 100%");
        await Assert.That(changes.Count).IsEqualTo(2);
        await Assert.That(changes[1]).IsEqualTo(10.0);

        // Invalid text is ignored without modifying the signal.
        view.Input(input, "not-a-number");
        await Assert.That(value.Value).IsEqualTo(10.0);
        await Assert.That(changes.Count).IsEqualTo(2);

        // External signal writes update DOM reactively without firing OnValueChange.
        value.Value = 0.0;
        await Assert.That(range.GetAttribute("style")).IsEqualTo("width: 50%");
        await Assert.That(input.GetAttribute("aria-valuenow")).IsEqualTo("0");
        await Assert.That(changes.Count).IsEqualTo(2);

        // Toggling ShowValue mounts/unmounts the value readout cleanly.
        showValue.Value = false;
        await Assert.That(view.FindAll("[data-slot=slider-value]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task DisabledBlocksUpdatesAndCallerAttributesForwardToRoot()
    {
        var disabled = new Signal<bool>(true);
        var value = new Signal<double>(40.0);
        var changes = new List<double>();

        using var view = TestRenderer.Render(new Slider
        {
            Value = value,
            Disabled = disabled,
            Name = "volume",
            OnValueChange = v => changes.Add(v),
            Attributes = [Attr("data-testid", "volume-slider"), Class("max-w-sm")],
        });

        var root = view.Find("[data-testid=volume-slider]");
        var input = view.Find("[data-slot=slider-input]");

        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("disabled");
        await Assert.That(root.GetAttribute("data-disabled")).IsEqualTo("true");
        await Assert.That(root.GetAttribute("class")).Contains("max-w-sm");
        await Assert.That(input.GetAttribute("name")).IsEqualTo("volume");
        await Assert.That(input.HasAttribute("disabled")).IsTrue();

        view.Input(input, "80");
        view.Change(input, "90");
        await Assert.That(value.Value).IsEqualTo(40.0);
        await Assert.That(changes.Count).IsEqualTo(0);

        disabled.Value = false;
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(root.GetAttribute("data-disabled")).IsNull();
        await Assert.That(input.HasAttribute("disabled")).IsFalse();

        view.Input(input, "80");
        await Assert.That(value.Value).IsEqualTo(80.0);
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var value = new Signal<double>(30.0);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new Slider
        {
            Value = value,
            ShowValue = true,
            AriaLabel = "Lifecycle slider",
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=slider]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=slider-range]").GetAttribute("style")).IsEqualTo("width: 30%");
            await Assert.That(view.Find("[data-slot=slider-value]").Text).IsEqualTo("30");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=slider]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}

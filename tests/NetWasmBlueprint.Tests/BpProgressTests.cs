using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ProgressTests
{
    [Test]
    public async Task DefaultProgressIsIndeterminateWithExpectedAriaAndClasses()
    {
        using var view = TestRenderer.Render(new BpProgress());

        var track = view.Find("[data-slot=progress]");
        var indicator = view.Find("[data-slot=progress-indicator]");

        await Assert.That(track.Tag).IsEqualTo("div");
        await Assert.That(track.GetAttribute("role")).IsEqualTo("progressbar");
        await Assert.That(track.GetAttribute("aria-valuemin")).IsEqualTo("0");
        await Assert.That(track.GetAttribute("aria-valuemax")).IsEqualTo("100");
        await Assert.That(track.GetAttribute("aria-valuenow")).IsNull();
        await Assert.That(track.GetAttribute("aria-valuetext")).IsNull();
        await Assert.That(track.GetAttribute("data-state")).IsEqualTo("indeterminate");
        await Assert.That(track.GetAttribute("data-value")).IsNull();
        await Assert.That(track.GetAttribute("data-max")).IsEqualTo("100");
        await Assert.That(track.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(track.GetAttribute("class")).Contains("h-2");
        await Assert.That(track.GetAttribute("class")).Contains("bg-primary/20");

        await Assert.That(indicator.GetAttribute("data-state")).IsEqualTo("indeterminate");
        await Assert.That(indicator.GetAttribute("style")).IsNull();
        await Assert.That(indicator.GetAttribute("class")).Contains("motion-safe:animate-[blueprint-progress_1.4s_linear_infinite]");
        await Assert.That(indicator.GetAttribute("class")).Contains("motion-reduce:mx-auto");
        await Assert.That(indicator.GetAttribute("class")).Contains("bg-primary");
        await Assert.That(view.FindAll("[data-slot=progress-label]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SizeVariantsAndUnknownFallbackEmitExpectedClasses()
    {
        var cases = new (string Input, string Normalized, string HeightClass)[]
        {
            ("sm", "sm", "h-1.5"),
            ("default", "default", "h-2"),
            ("lg", "lg", "h-4"),
            ("unknown-size", "default", "h-2"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new BpProgress
            {
                Size = item.Input,
                Value = 50.0,
            });

            var track = view.Find("[data-slot=progress]");
            await Assert.That(track.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(track.GetAttribute("class")).Contains(item.HeightClass);
        }
    }

    [Test]
    public async Task DeterminateProgressComputesClampedWidthStateAndAria()
    {
        var cases = new (double? Value, double Max, string State, string? ValueNow, string MaxAttr, string? Style)[]
        {
            (60.0, 100.0, "loading", "60", "100", "width: 60%"),
            (100.0, 100.0, "complete", "100", "100", "width: 100%"),
            (3.0, 10.0, "loading", "3", "10", "width: 30%"),
            (150.0, 100.0, "complete", "100", "100", "width: 100%"),
            (-25.0, 100.0, "loading", "0", "100", "width: 0%"),
            (50.0, 0.0, "loading", "0", "0", "width: 0%"),
            (double.NaN, 100.0, "indeterminate", null, "100", null),
        };

        foreach (var item in cases)
        {
            var valueSignal = new Signal<double?>(item.Value);
            using var view = TestRenderer.Render(new BpProgress
            {
                Value = valueSignal,
                Max = item.Max,
            });

            var track = view.Find("[data-slot=progress]");
            var indicator = view.Find("[data-slot=progress-indicator]");

            await Assert.That(track.GetAttribute("data-state")).IsEqualTo(item.State);
            await Assert.That(track.GetAttribute("aria-valuenow")).IsEqualTo(item.ValueNow);
            await Assert.That(track.GetAttribute("aria-valuemax")).IsEqualTo(item.MaxAttr);
            await Assert.That(indicator.GetAttribute("data-state")).IsEqualTo(item.State);
            await Assert.That(indicator.GetAttribute("style")).IsEqualTo(item.Style);
        }
    }

    [Test]
    public async Task ShowLabelCustomFormatAndGetValueLabelWorkAndOmitLabelWhenIndeterminate()
    {
        var value = new Signal<double?>(7.0);
        using var view = TestRenderer.Render(new BpProgress
        {
            Value = value,
            Max = 10.0,
            ShowLabel = true,
            LabelFormat = "{0}% done",
            GetValueLabel = (v, m) => $"{v} of {m} files",
        });

        var track = view.Find("[data-slot=progress]");
        var label = view.Find("[data-slot=progress-label]");

        await Assert.That(track.GetAttribute("aria-valuetext")).IsEqualTo("7 of 10 files");
        await Assert.That(label.Text).IsEqualTo("70% done");

        value.Value = null;
        await Assert.That(track.GetAttribute("aria-valuetext")).IsNull();
        await Assert.That(track.GetAttribute("aria-valuenow")).IsNull();
        await Assert.That(view.FindAll("[data-slot=progress-label]").Count).IsEqualTo(0);

        value.Value = 10.0;
        await Assert.That(track.GetAttribute("aria-valuetext")).IsEqualTo("10 of 10 files");
        await Assert.That(view.Find("[data-slot=progress-label]").Text).IsEqualTo("100% done");
    }

    [Test]
    public async Task CallerAttributesAndIndicatorClassForwardCleanly()
    {
        var indicatorClass = new Signal<string?>("bg-emerald-500");
        using var view = TestRenderer.Render(new BpProgress
        {
            Value = 40.0,
            IndicatorClass = indicatorClass,
            Attributes = [Attr("data-testid", "upload-bar"), Attr("aria-label", "Upload progress"), Class("w-64")],
        });

        var track = view.Find("[data-testid=upload-bar]");
        var indicator = view.Find("[data-slot=progress-indicator]");

        await Assert.That(track.GetAttribute("role")).IsEqualTo("progressbar");
        await Assert.That(track.GetAttribute("aria-label")).IsEqualTo("Upload progress");
        await Assert.That(track.GetAttribute("class")).Contains("w-64");
        await Assert.That(track.GetAttribute("class")).Contains("rounded-full");

        await Assert.That(indicator.GetAttribute("class")).Contains("bg-emerald-500");
        await Assert.That(indicator.GetAttribute("class")).DoesNotContain("bg-primary");

        indicatorClass.Value = "duration-500";
        await Assert.That(indicator.GetAttribute("class")).Contains("bg-primary");
        await Assert.That(indicator.GetAttribute("class")).Contains("duration-500");
    }

    [Test]
    public async Task ReactiveUpdatesAndTwentyLifecycleCyclesWorkCleanly()
    {
        var value = new Signal<double?>(null);
        var showLabel = new Signal<bool>(false);
        var visible = new Signal<bool>(true);

        using var view = TestRenderer.Render(new Host(() => Div(When(
            () => visible.Value,
            () => new BpProgress
            {
                Value = value,
                ShowLabel = showLabel,
                Attributes = [Attr("aria-label", "Sync")],
            }.Render()))));

        var track = view.Find("[data-slot=progress]");
        await Assert.That(track.GetAttribute("data-state")).IsEqualTo("indeterminate");

        value.Value = 45.0;
        showLabel.Value = true;
        await Assert.That(track.GetAttribute("data-state")).IsEqualTo("loading");
        await Assert.That(track.GetAttribute("aria-valuenow")).IsEqualTo("45");
        await Assert.That(view.Find("[data-slot=progress-indicator]").GetAttribute("style")).IsEqualTo("width: 45%");
        await Assert.That(view.Find("[data-slot=progress-label]").Text).IsEqualTo("45%");

        value.Value = 100.0;
        await Assert.That(track.GetAttribute("data-state")).IsEqualTo("complete");
        await Assert.That(view.Find("[data-slot=progress-label]").Text).IsEqualTo("100%");

        for (var i = 0; i < 20; i++)
        {
            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=progress]").Count).IsEqualTo(0);

            value.Value = i % 2 == 0 ? (double?)(i * 5) : null;
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=progress]").Count).IsEqualTo(1);
        }
    }

    private sealed class Host(Func<Node> build) : Component
    {
        protected override Node Build() => build();
    }
}

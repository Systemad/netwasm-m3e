using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using NwUi.Icons;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class NewComponentsTests
{
    [Test]
    public async Task MdIconRendersSizeToneAndAccessibility()
    {
        using var decView = TestRenderer.Render(new MdIcon { Of = Lucide.Heart, Size = "lg", Tone = "primary" });
        var dec = decView.Find("[data-slot=md-icon]");
        await Assert.That(dec.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(dec.GetAttribute("class") ?? "").Contains("size-8");
        await Assert.That(dec.GetAttribute("class") ?? "").Contains("text-m3-primary");
        decView.Dispose();

        using var labView = TestRenderer.Render(new MdIcon { Of = Lucide.Trash, Tone = "error", Label = "Delete" });
        var lab = labView.Find("[data-slot=md-icon]");
        await Assert.That(lab.GetAttribute("role")).IsEqualTo("img");
        await Assert.That(lab.GetAttribute("aria-label")).IsEqualTo("Delete");
        await Assert.That(lab.GetAttribute("class") ?? "").Contains("text-m3-error");
    }

    [Test]
    public async Task MdImageHandlesFallbackRecoveryAndCaption()
    {
        var src = new Signal<string?>("/broken.png");
        using var view = TestRenderer.Render(new MdImage
        {
            Src = new Prop<string?>(() => src.Value),
            Alt = "Hero",
            AspectRatio = "16:9",
            Shape = "lg",
            Caption = new Slot("Figure 1"),
        });

        await Assert.That(view.Find("[data-slot=md-image-figure]").Tag).IsEqualTo("figure");
        await Assert.That(view.Find("[data-slot=md-image-caption]").Text).IsEqualTo("Figure 1");
        var img = view.Find("[data-slot=md-image-img]");
        await Assert.That(img.GetAttribute("src")).IsEqualTo("/broken.png");

        // Trigger error -> shows fallback
        view.Dispatch(img, new DomEvent("error"));
        await Assert.That(view.FindAll("[data-slot=md-image-fallback]").Count).IsEqualTo(1);

        // Changing Src automatically recovers and re-renders <img>
        src.Value = "/recovered.png";
        await Assert.That(view.Find("[data-slot=md-image-img]").GetAttribute("src")).IsEqualTo("/recovered.png");
    }

    [Test]
    public async Task MdDescriptionListRendersSemanticDlDtDd()
    {
        using var view = TestRenderer.Render(new MdDescriptionList
        {
            Columns = 2,
            Variant = "tonal",
            Layout = "stacked",
            Dense = true,
            ChildContent = new Slot(() => Spread(
                new MdDescriptionItem { Term = "Region", ChildContent = new Slot("Stockholm") },
                new MdDescriptionItem { Term = "Status", ChildContent = new Slot("Healthy") })),
        });

        var dl = view.Find("[data-slot=md-description-list]");
        await Assert.That(dl.Tag).IsEqualTo("dl");
        await Assert.That(dl.GetAttribute("class") ?? "").Contains("sm:grid-cols-2");
        await Assert.That(dl.GetAttribute("class") ?? "").Contains("bg-m3-surface-container-low");
        var terms = view.FindAll("[data-slot=md-description-term]");
        var values = view.FindAll("[data-slot=md-description-value]");
        await Assert.That(terms.Count).IsEqualTo(2);
        await Assert.That(terms[0].Text).IsEqualTo("Region");
        await Assert.That(values[0].Text).IsEqualTo("Stockholm");
    }

    [Test]
    public async Task MdTimeFieldOpensM3EPopoverAndUpdatesSignal()
    {
        var time = new Signal<string>("09:30");
        using var view = TestRenderer.Render(new MdTimeField
        {
            Label = "Standup",
            Value = time,
            Min = "08:00",
            Max = "18:00",
            Step = 900,
        });

        var trigger = view.Find("[data-slot=md-time-field]");
        await Assert.That(view.Find("[data-slot=md-time-field-value]").Text).IsEqualTo("09:30");
        view.Click(trigger);
        view.Click(view.Find("[data-hour='10']"));
        view.Click(view.Find("[data-minute='15']"));
        await Assert.That(time.Value).IsEqualTo("10:15");
        await Assert.That(view.Find("[data-slot=md-time-field-value]").Text).IsEqualTo("10:15");
    }

    [Test]
    public async Task MdCalendarAndMdDatePickersRenderDateRangeAndDateTime()
    {
        var day = new Signal<DateTime?>(new DateTime(2026, 6, 15));
        using var calView = TestRenderer.Render(new MdCalendar { Value = day, Today = new DateTime(2026, 6, 15) });
        await Assert.That(calView.Find("[data-slot=md-calendar]").Tag).IsEqualTo("div");
        calView.Dispose();

        var range = new Signal<MdDateRange?>(new MdDateRange(new DateTime(2026, 6, 10), new DateTime(2026, 6, 18)));
        using var rangeView = TestRenderer.Render(new MdDateRangePicker
        {
            Label = "Sprint",
            Value = range,
            Clearable = true,
            Presets = [MdDateRangePreset.LastDays(7, new DateTime(2026, 6, 15))],
        });
        await Assert.That(rangeView.Find("[data-slot=md-date-range-picker-value]").Text).Contains("Jun 10, 2026");
        await Assert.That(rangeView.Find("[data-slot=md-date-range-picker-value]").Text).Contains("Jun 18, 2026");
        rangeView.Click(rangeView.Find("[data-slot=md-date-range-picker-clear]"));
        await Assert.That(range.Value).IsNull();
        rangeView.Dispose();

        var dt = new Signal<DateTime?>(new DateTime(2026, 6, 15, 14, 30, 0));
        using var dtView = TestRenderer.Render(new MdDateTimePicker { Label = "Deploy", Value = dt, Clearable = true });
        await Assert.That(dtView.Find("[data-slot=md-date-time-picker-date]").Text).Contains("Jun 15, 2026");
        await Assert.That(dtView.Find("[data-slot=md-date-time-picker-time]").Text).Contains("14:30");
        dtView.Click(dtView.Find("[data-slot=md-date-time-picker-clear]"));
        await Assert.That(dt.Value).IsNull();
        dtView.Dispose();

        var typed = new Signal<DateTime?>(new DateTime(2026, 6, 15));
        using var edView = TestRenderer.Render(new MdDatePicker { Label = "ISO", Editable = true, Format = "iso", Value = typed });
        var edInput = edView.Find("[data-slot=md-date-picker]");
        await Assert.That(edInput.Tag).IsEqualTo("input");
        edView.Input(edInput, "2026-07-04");
        edView.KeyDown(edInput, "Enter");
        await Assert.That(typed.Value).IsEqualTo(new DateTime(2026, 7, 4));
    }

    [Test]
    public async Task MdChartAndMdSparklineRenderAccessibleOutputAndDynamicThemeTokens()
    {
        var themeCss = MdTheme.ToStyle(255, 155, dark: false, variant: "expressive");
        await Assert.That(themeCss).Contains("--m3-chart-1:");
        await Assert.That(themeCss).Contains("--m3-chart-5:");
        await Assert.That(themeCss).Contains("--m3-chart-grid:");

        using var chartView = TestRenderer.Render(new MdChart
        {
            Label = "Monthly revenue",
            Labels = new[] { "Jan", "Feb", "Mar" },
            Series = new[] { new MdChartSeries("Revenue", [100, 140, 180]) },
            Type = MdChartType.Area,
        });

        await Assert.That(chartView.Find("[data-slot=md-chart]").Tag).IsEqualTo("div");
        await Assert.That(chartView.Find("table caption").Text).IsEqualTo("Monthly revenue");
        await Assert.That(chartView.FindAll("tbody tr").Count).IsEqualTo(3);
        chartView.Dispose();

        using var sparkView = TestRenderer.Render(new MdSparkline
        {
            Label = "7-day trend",
            Values = new double[] { 10, 20, 15, 30 },
            Type = MdChartType.Line,
        });

        var svg = sparkView.Find("[data-slot=md-sparkline]");
        await Assert.That(svg.GetAttribute("role")).IsEqualTo("img");
        await Assert.That(svg.GetAttribute("aria-label")).IsEqualTo("7-day trend");
    }
}

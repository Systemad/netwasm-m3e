using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class M3BatchATests
{
    [Test]
    public async Task MdIconButtonAndMdFabRenderVariantsAndToggleMorph()
    {
        var selected = new Signal<bool>(false);
        using var ibView = TestRenderer.Render(new MdIconButton
        {
            Variant = "filled",
            Toggle = true,
            Selected = selected,
            ChildContent = new Slot("★"),
            Attributes = [Attr("aria-label", "Favorite")],
        });

        var ib = ibView.Find("[data-slot=md-icon-button]");
        await Assert.That(ib.GetAttribute("class")).Contains("rounded-[20px]");
        ibView.Click(ib);
        await Assert.That(selected.Value).IsTrue();
        await Assert.That(ib.GetAttribute("class")).Contains("rounded-m3-md");
        ibView.Dispose();

        var fabClicks = 0;
        using var fabView = TestRenderer.Render(new MdFab
        {
            Variant = "tertiary",
            Extended = true,
            OnClick = () => fabClicks++,
            ChildContent = new Slot("Compose"),
        });

        var fab = fabView.Find("[data-slot=md-fab]");
        await Assert.That(fab.GetAttribute("data-extended")).IsEqualTo("true");
        await Assert.That(fab.GetAttribute("class")).Contains("bg-m3-tertiary-container");
        fabView.Click(fab);
        await Assert.That(fabClicks).IsEqualTo(1);
    }

    [Test]
    public async Task MdCheckboxMdRadioGroupAndMdTextFieldUpdateSignals()
    {
        var cb = new Signal<bool>(false);
        using var cbView = TestRenderer.Render(new MdCheckbox { Checked = cb, Attributes = [Attr("aria-label", "Accept")] });
        var box = cbView.Find("[data-slot=md-checkbox]");
        await Assert.That(box.Tag).IsEqualTo("input");
        await Assert.That(box.GetAttribute("type")).IsEqualTo("checkbox");
        await Assert.That(box.GetAttribute("aria-checked")).IsEqualTo("false");
        cbView.Dispatch(box, new DomEvent("change", isChecked: true));
        await Assert.That(cb.Value).IsTrue();
        await Assert.That(box.GetAttribute("aria-checked")).IsEqualTo("true");
        cbView.Dispose();

        var radio = new Signal<string?>("a");
        using var radView = TestRenderer.Render(new MdRadioGroup
        {
            Value = radio,
            ChildContent = new Slot(() => Spread(
                new MdRadio { Value = "a", ChildContent = new Slot("A") },
                new MdRadio { Value = "b", ChildContent = new Slot("B") })),
        });
        var radios = radView.FindAll("[data-slot=md-radio]");
        await Assert.That(radios[0].Tag).IsEqualTo("input");
        await Assert.That(radios[0].GetAttribute("type")).IsEqualTo("radio");
        await Assert.That(radios[0].GetAttribute("name")).IsEqualTo(radios[1].GetAttribute("name"));
        radView.Dispatch(radios[1], new DomEvent("change", isChecked: true));
        await Assert.That(radio.Value).IsEqualTo("b");
        radView.Dispose();

        var text = new Signal<string>("");
        using var tfView = TestRenderer.Render(new MdTextField { Variant = "filled", Label = "Name", Value = text });
        var input = tfView.Find("[data-slot=md-text-field-input]");
        tfView.Input(input, "M3E");
        await Assert.That(text.Value).IsEqualTo("M3E");
    }

    [Test]
    public async Task MdSliderMdProgressAndMdLoadingIndicatorRenderWavyAndMorphStates()
    {
        var sliderVal = new Signal<double>(40);
        using var slView = TestRenderer.Render(new MdSlider { Value = sliderVal, ShowValue = true, AriaLabel = "Volume" });
        slView.Input(slView.Find("[data-slot=md-slider-input]"), "75");
        await Assert.That(sliderVal.Value).IsEqualTo(75);
        await Assert.That(slView.Find("[data-slot=md-slider-value]").Text).IsEqualTo("75");
        slView.Dispose();

        using var progView = TestRenderer.Render(new MdProgress { Variant = "wavy", Value = 60, Attributes = [Attr("aria-label", "Wavy")] });
        var prog = progView.Find("[data-slot=md-progress]");
        await Assert.That(prog.GetAttribute("data-variant")).IsEqualTo("wavy");
        await Assert.That(prog.GetAttribute("aria-valuenow")).IsEqualTo("60");
        await Assert.That(progView.FindAll("svg").Count).IsEqualTo(1);
        progView.Dispose();

        using var loadView = TestRenderer.Render(new MdLoadingIndicator { Contained = true, Size = "lg" });
        var loader = loadView.Find("[data-slot=md-loading-indicator]");
        await Assert.That(loader.GetAttribute("role")).IsEqualTo("status");
        await Assert.That(loader.GetAttribute("data-contained")).IsEqualTo("true");
    }

    [Test]
    public async Task MdDividerMdListMdAvatarMdSkeletonAndMdTypographyRenderProperly()
    {
        using var view = TestRenderer.Render(new Host(() => Div(
            new MdList
            {
                ChildContent = new Slot(() => Spread(
                    new MdListItem
                    {
                        Headline = "Row 1",
                        SupportingText = "Detail",
                        Leading = new Slot(() => new MdAvatar { Fallback = "AL", Tone = "secondary" }.Render()),
                    },
                    new MdDivider { Inset = true })),
            }.Render(),
            new MdSkeleton { Shape = "lg" }.Render(),
            new MdTypography { Role = "title", Size = "md", Emphasized = true, ChildContent = new Slot("Bold title") }.Render())));

        await Assert.That(view.Find("[data-slot=md-list-headline]").Text).IsEqualTo("Row 1");
        await Assert.That(view.Find("[data-slot=md-avatar-fallback]").Text).IsEqualTo("AL");
        await Assert.That(view.Find("[data-slot=md-divider]").GetAttribute("role")).IsEqualTo("presentation");
        await Assert.That(view.Find("[data-slot=md-skeleton]").GetAttribute("class")).Contains("rounded-m3-lg");
        await Assert.That(view.Find("[data-slot=md-typography]").GetAttribute("class")).Contains("font-bold");
    }

    private sealed class Host(Func<Node> build) : Component
    {
        protected override Node Build() => build();
    }
}

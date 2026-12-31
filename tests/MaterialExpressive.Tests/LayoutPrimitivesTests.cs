using NetWasm.UI;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class LayoutPrimitivesTests
{
    [Test]
    public async Task MdStackHStackVStackItemAndSpacerRenderExpectedClasses()
    {
        using var stackView = TestRenderer.Render(new MdStack
        {
            Direction = "horizontal",
            Gap = "lg",
            Align = "center",
            Justify = "between",
            Wrap = true,
            FullWidth = true,
            ChildContent = new Slot(() => Spread(
                new MdStackItem { Grow = true, AlignSelf = "start", ChildContent = new Slot("A") },
                new MdSpacer(),
                new MdStackItem { Shrink = false, ChildContent = new Slot("B") })),
        });

        var stack = stackView.Find("[data-slot=md-stack]");
        await Assert.That(stack.GetAttribute("data-direction")).IsEqualTo("horizontal");
        var stackCls = stack.GetAttribute("class") ?? "";
        await Assert.That(stackCls).Contains("flex-row");
        await Assert.That(stackCls).Contains("gap-6");
        await Assert.That(stackCls).Contains("items-center");
        await Assert.That(stackCls).Contains("justify-between");
        await Assert.That(stackCls).Contains("flex-wrap");
        await Assert.That(stackCls).Contains("w-full");

        var items = stackView.FindAll("[data-slot=md-stack-item]");
        await Assert.That(items.Count).IsEqualTo(2);
        await Assert.That(items[0].GetAttribute("class") ?? "").Contains("flex-1");
        await Assert.That(items[0].GetAttribute("class") ?? "").Contains("self-start");
        await Assert.That(items[1].GetAttribute("class") ?? "").Contains("shrink-0");

        var spacer = stackView.Find("[data-slot=md-spacer]");
        await Assert.That(spacer.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(spacer.GetAttribute("class") ?? "").Contains("flex-1");
        stackView.Dispose();

        using var hView = TestRenderer.Render(new MdHStack { Gap = "sm", ChildContent = new Slot("H") });
        var hCls = hView.Find("[data-slot=md-hstack]").GetAttribute("class") ?? "";
        await Assert.That(hCls).Contains("flex-row");
        await Assert.That(hCls).Contains("items-center");
        await Assert.That(hCls).Contains("gap-2");
        hView.Dispose();

        using var vView = TestRenderer.Render(new MdVStack { Gap = "xs", ChildContent = new Slot("V") });
        var vCls = vView.Find("[data-slot=md-vstack]").GetAttribute("class") ?? "";
        await Assert.That(vCls).Contains("flex-col");
        await Assert.That(vCls).Contains("items-stretch");
        await Assert.That(vCls).Contains("gap-1");
    }

    [Test]
    public async Task MdCenterAndMdWrapRenderExpectedClasses()
    {
        using var centerView = TestRenderer.Render(new MdCenter
        {
            Inline = true,
            FullWidth = true,
            FullHeight = true,
            ChildContent = new Slot("Centered"),
        });

        var centerCls = centerView.Find("[data-slot=md-center]").GetAttribute("class") ?? "";
        await Assert.That(centerCls).Contains("inline-flex");
        await Assert.That(centerCls).Contains("items-center");
        await Assert.That(centerCls).Contains("justify-center");
        await Assert.That(centerCls).Contains("w-full");
        await Assert.That(centerCls).Contains("h-full");
        centerView.Dispose();

        using var wrapView = TestRenderer.Render(new MdWrap
        {
            Gap = "md",
            Align = "start",
            Justify = "center",
            FullWidth = true,
            ChildContent = new Slot("Wrapped"),
        });

        var wrapCls = wrapView.Find("[data-slot=md-wrap]").GetAttribute("class") ?? "";
        await Assert.That(wrapCls).Contains("flex-wrap");
        await Assert.That(wrapCls).Contains("gap-4");
        await Assert.That(wrapCls).Contains("items-start");
        await Assert.That(wrapCls).Contains("justify-center");
        await Assert.That(wrapCls).Contains("w-full");
        wrapView.Dispose();

        using var boxView = TestRenderer.Render(new MdBox
        {
            Ps = "xl",
            Pe = "sm",
            Py = "md",
            Mt = "sm",
            Mx = "auto",
            FullWidth = true,
            ChildContent = new Slot("Boxed"),
        });

        var boxCls = boxView.Find("[data-slot=md-box]").GetAttribute("class") ?? "";
        await Assert.That(boxCls).Contains("ps-8");
        await Assert.That(boxCls).Contains("pe-2");
        await Assert.That(boxCls).Contains("py-4");
        await Assert.That(boxCls).Contains("mt-2");
        await Assert.That(boxCls).Contains("mx-auto");
        await Assert.That(boxCls).Contains("w-full");
        boxView.Dispose();

        using var cardView = TestRenderer.Render(new MdCard
        {
            Image = "/cover.jpg",
            ImageAlt = "Cover image",
            MediaPosition = "start",
            MediaSize = "sm",
            ChildContent = new Slot("Body"),
        });

        var card = cardView.Find("[data-slot=md-card]");
        await Assert.That(card.GetAttribute("data-media-position")).IsEqualTo("start");
        await Assert.That(card.GetAttribute("class") ?? "").Contains("flex-row");
        var img = cardView.Find("[data-slot=md-card-media] img");
        await Assert.That(img.GetAttribute("src")).IsEqualTo("/cover.jpg");
        await Assert.That(img.GetAttribute("alt")).IsEqualTo("Cover image");
        await Assert.That(cardView.Find("[data-slot=md-card-body]").GetAttribute("class") ?? "").Contains("p-5");
    }
}

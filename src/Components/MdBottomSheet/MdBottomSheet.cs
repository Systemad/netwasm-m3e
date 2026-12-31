using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive modal bottom sheet powered by <c>NwUi.Primitives</c> native <c>&lt;dialog&gt;</c>.
/// Compose with <see cref="MdBottomSheetTrigger"/>, <see cref="MdBottomSheetContent"/>, <see cref="MdBottomSheetHeader"/>,
/// <see cref="MdBottomSheetTitle"/>, <see cref="MdBottomSheetDescription"/>, <see cref="MdBottomSheetFooter"/>, and <see cref="MdBottomSheetClose"/>.
/// </summary>
public sealed class MdBottomSheet : Component
{
    /// <summary>Controlled open state signal.</summary>
    public Signal<bool>? Open { get; set; }

    /// <summary>Initial open state when <see cref="Open"/> is not supplied.</summary>
    public bool DefaultOpen { get; set; }

    /// <summary>Callback invoked when the sheet opens or closes.</summary>
    public Action<bool>? OnOpenChange { get; set; }

    /// <summary>Trigger and bottom sheet content children.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Dialog
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-bottom-sheet"), .. Attributes],
    }.Render();
}

/// <summary>Button that opens the parent <see cref="MdBottomSheet"/>. Pass <c>Variant="none"</c> for unstyled triggers.</summary>
public sealed class MdBottomSheetTrigger : Component
{
    /// <summary>M3 button variant (<c>filled</c>, <c>tonal</c>, <c>elevated</c>, <c>outlined</c>, <c>text</c>, or <c>none</c>).</summary>
    public string Variant { get; set; } = "tonal";

    /// <summary>M3 button size (<c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, <c>xl</c>).</summary>
    public string Size { get; set; } = "sm";

    /// <summary>Trigger button content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-bottom-sheet-trigger"), .. Attributes]
            : [Attr("data-slot", "md-bottom-sheet-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Sliding bottom sheet surface (<c>rounded-t-m3-xl</c>, <c>surface-container-low</c>) with optional M3 drag handle pill.</summary>
public sealed class MdBottomSheetContent : Component
{
    /// <summary>Closes the sheet when clicking the scrim above the panel.</summary>
    public Prop<bool> CloseOnBackdrop { get; set; } = true;

    /// <summary>Renders the centered 32x4dp M3 drag handle pill at the top of the sheet.</summary>
    public bool ShowHandle { get; set; } = true;

    /// <summary>Sheet header, body, and footer content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var content = ChildContent;
        return new P.DialogContent
        {
            CloseOnBackdrop = CloseOnBackdrop,
            ChildContent = new Slot(() => new Content[]
            {
                ShowHandle
                    ? Div(
                        Attr("data-slot", "md-bottom-sheet-handle"),
                        Attr("aria-hidden", "true"),
                        Class("mx-auto mb-1 h-1 w-8 shrink-0 rounded-m3-full bg-m3-on-surface-variant/40"))
                    : Spread(),
                content is null ? Spread() : content,
            }),
            Attributes =
            [
                Attr("data-slot", "md-bottom-sheet-content"),
                Class(
                    "mx-auto mt-auto mb-0 w-full max-w-[40rem] flex-col gap-4 rounded-t-m3-xl bg-m3-surface-container-low px-6 pt-3 pb-6 text-m3-on-surface shadow-m3-3 outline-hidden " +
                    "not-open:hidden open:flex " +
                    "translate-y-full transition-[translate,display,overlay] transition-discrete duration-350 ease-[cubic-bezier(0.2,0,0,1)] " +
                    "open:translate-y-0 starting:open:translate-y-full " +
                    "backdrop:bg-m3-scrim/45 backdrop:opacity-0 backdrop:transition-[opacity,display,overlay] backdrop:transition-discrete backdrop:duration-200 backdrop:ease-m3-default-effects " +
                    "open:backdrop:opacity-100 starting:open:backdrop:opacity-0 " +
                    "motion-reduce:transition-none motion-reduce:backdrop:transition-none"),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Groups the sheet title and description.</summary>
public sealed class MdBottomSheetHeader : Component
{
    /// <summary>Header content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-bottom-sheet-header"),
        Splat(Attributes, "flex flex-col gap-1.5 text-start"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Accessible heading for <see cref="MdBottomSheetContent"/>.</summary>
public sealed class MdBottomSheetTitle : Component
{
    /// <summary>Title text.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTitle
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-bottom-sheet-title"), Class("text-xl leading-7 font-medium text-m3-on-surface"), .. Attributes],
    }.Render();
}

/// <summary>Supporting description for <see cref="MdBottomSheetContent"/>.</summary>
public sealed class MdBottomSheetDescription : Component
{
    /// <summary>Description text.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogDescription
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-bottom-sheet-description"), Class("text-sm leading-5 text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Action row at the bottom of the sheet.</summary>
public sealed class MdBottomSheetFooter : Component
{
    /// <summary>Footer actions.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-bottom-sheet-footer"),
        Splat(Attributes, "mt-2 flex flex-wrap items-center justify-end gap-2"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Button that closes the parent <see cref="MdBottomSheet"/>.</summary>
public sealed class MdBottomSheetClose : Component
{
    /// <summary>M3 button variant (<c>text</c>, <c>filled</c>, <c>tonal</c>, <c>outlined</c>, <c>elevated</c>, or <c>none</c>).</summary>
    public string Variant { get; set; } = "text";

    /// <summary>M3 button size (<c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, <c>xl</c>).</summary>
    public string Size { get; set; } = "sm";

    /// <summary>Close button label.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogClose
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-bottom-sheet-close"), .. Attributes]
            : [Attr("data-slot", "md-bottom-sheet-close"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

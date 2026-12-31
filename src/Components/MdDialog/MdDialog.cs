using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive modal dialog powered by <c>NwUi.Primitives</c> native <c>&lt;dialog&gt;</c>.
/// Compose with <see cref="MdDialogTrigger"/>, <see cref="MdDialogContent"/>, <see cref="MdDialogHeader"/>,
/// <see cref="MdDialogTitle"/>, <see cref="MdDialogDescription"/>, <see cref="MdDialogFooter"/>, and <see cref="MdDialogClose"/>.
/// </summary>
public sealed class MdDialog : Component
{
    /// <summary>Controlled open state signal.</summary>
    public Signal<bool>? Open { get; set; }

    /// <summary>Initial open state when <see cref="Open"/> is not supplied.</summary>
    public bool DefaultOpen { get; set; }

    /// <summary>Callback invoked when the dialog opens or closes.</summary>
    public Action<bool>? OnOpenChange { get; set; }

    /// <summary>Trigger and dialog content children.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Dialog
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-dialog"), .. Attributes],
    }.Render();
}

/// <summary>Button that opens the parent <see cref="MdDialog"/>. Pass <c>Variant="none"</c> for unstyled triggers.</summary>
public sealed class MdDialogTrigger : Component
{
    /// <summary>M3 button variant (<c>filled</c>, <c>tonal</c>, <c>elevated</c>, <c>outlined</c>, <c>text</c>, or <c>none</c>).</summary>
    public string Variant { get; set; } = "tonal";

    /// <summary>M3 button size (<c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, <c>xl</c>).</summary>
    public string Size { get; set; } = "sm";

    /// <summary>Trigger button label and optional icon.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-dialog-trigger"), .. Attributes]
            : [Attr("data-slot", "md-dialog-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Modal M3 dialog surface (<c>rounded-m3-xl</c>, <c>surface-container-high</c>, elevation 3) with focus trap and Escape handling.</summary>
public sealed class MdDialogContent : Component
{
    /// <summary>Closes the dialog when clicking the scrim outside the panel.</summary>
    public Prop<bool> CloseOnBackdrop { get; set; } = true;

    /// <summary>Dialog header, body, and footer content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogContent
    {
        CloseOnBackdrop = CloseOnBackdrop,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-dialog-content"),
            Class(
                "m-auto w-full max-w-[calc(100%-2rem)] flex-col gap-4 rounded-m3-xl bg-m3-surface-container-high p-6 text-m3-on-surface shadow-m3-3 outline-hidden " +
                "not-open:hidden open:flex sm:max-w-[28rem] " +
                "scale-95 opacity-0 transition-[opacity,scale,display,overlay] transition-discrete duration-250 ease-[cubic-bezier(0.2,0,0,1)] " +
                "open:scale-100 open:opacity-100 starting:open:scale-95 starting:open:opacity-0 " +
                "backdrop:bg-m3-scrim/45 backdrop:opacity-0 backdrop:transition-[opacity,display,overlay] backdrop:transition-discrete backdrop:duration-200 backdrop:ease-m3-default-effects " +
                "open:backdrop:opacity-100 starting:open:backdrop:opacity-0 " +
                "motion-reduce:transition-none motion-reduce:backdrop:transition-none"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Groups the icon, <see cref="MdDialogTitle"/>, and <see cref="MdDialogDescription"/>.</summary>
public sealed class MdDialogHeader : Component
{
    /// <summary>Header content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-dialog-header"),
        Splat(Attributes, "flex flex-col gap-2 text-start"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Accessible heading for <see cref="MdDialogContent"/>.</summary>
public sealed class MdDialogTitle : Component
{
    /// <summary>Title text.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTitle
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-dialog-title"), Class("text-2xl leading-8 font-normal tracking-tight text-m3-on-surface"), .. Attributes],
    }.Render();
}

/// <summary>Supporting text announced alongside <see cref="MdDialogTitle"/>.</summary>
public sealed class MdDialogDescription : Component
{
    /// <summary>Description text.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogDescription
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-dialog-description"), Class("text-sm leading-5 text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Action button row aligned to the inline end of the dialog.</summary>
public sealed class MdDialogFooter : Component
{
    /// <summary>Action buttons (typically <see cref="MdDialogClose"/> and a confirm action).</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-dialog-footer"),
        Splat(Attributes, "mt-2 flex flex-wrap items-center justify-end gap-2"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Button that closes the parent <see cref="MdDialog"/>. Defaults to M3 <c>text</c> button style.</summary>
public sealed class MdDialogClose : Component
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
            ? [Attr("data-slot", "md-dialog-close"), .. Attributes]
            : [Attr("data-slot", "md-dialog-close"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

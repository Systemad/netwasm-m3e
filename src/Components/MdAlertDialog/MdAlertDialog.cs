using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive confirmation and destructive alert dialog powered by <c>NwUi.Primitives</c> <c>AlertDialog</c>.
/// Blocks backdrop dismiss so the user makes an explicit choice via <see cref="MdAlertDialogCancel"/> or <see cref="MdAlertDialogAction"/>.
/// </summary>
public sealed class MdAlertDialog : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialog
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-alert-dialog"), .. Attributes],
    }.Render();
}

/// <summary>Trigger button that opens the parent <see cref="MdAlertDialog"/>.</summary>
public sealed class MdAlertDialogTrigger : Component
{
    public string Variant { get; set; } = "tonal";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialogTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-alert-dialog-trigger"), .. Attributes]
            : [Attr("data-slot", "md-alert-dialog-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Modal M3 alert dialog surface (<c>rounded-m3-xl</c>, <c>surface-container-high</c>, elevation 3).</summary>
public sealed class MdAlertDialogContent : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialogContent
    {
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-alert-dialog-content"),
            Class(
                "m-auto w-full max-w-[calc(100%-2rem)] flex-col gap-4 rounded-m3-xl bg-m3-surface-container-high p-6 text-m3-on-surface shadow-m3-3 outline-hidden " +
                "not-open:hidden open:flex sm:max-w-[26rem] " +
                "scale-95 opacity-0 transition-[opacity,scale,display,overlay] transition-discrete duration-250 ease-[cubic-bezier(0.2,0,0,1)] " +
                "open:scale-100 open:opacity-100 starting:open:scale-95 starting:open:opacity-0 " +
                "backdrop:bg-m3-scrim/45 backdrop:opacity-0 backdrop:transition-[opacity,display,overlay] backdrop:transition-discrete backdrop:duration-200 backdrop:ease-m3-default-effects " +
                "open:backdrop:opacity-100 starting:open:backdrop:opacity-0 " +
                "motion-reduce:transition-none motion-reduce:backdrop:transition-none"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Header group for <see cref="MdAlertDialogTitle"/> and <see cref="MdAlertDialogDescription"/>.</summary>
public sealed class MdAlertDialogHeader : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-alert-dialog-header"),
        Splat(Attributes, "flex flex-col gap-2 text-start"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Accessible heading for <see cref="MdAlertDialogContent"/>.</summary>
public sealed class MdAlertDialogTitle : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialogTitle
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-alert-dialog-title"), Class("text-2xl leading-8 font-normal tracking-tight text-m3-on-surface"), .. Attributes],
    }.Render();
}

/// <summary>Supporting explanation announced alongside <see cref="MdAlertDialogTitle"/>.</summary>
public sealed class MdAlertDialogDescription : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialogDescription
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-alert-dialog-description"), Class("text-sm leading-5 text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Action row aligned to the inline end of <see cref="MdAlertDialogContent"/>.</summary>
public sealed class MdAlertDialogFooter : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-alert-dialog-footer"),
        Splat(Attributes, "mt-2 flex flex-wrap items-center justify-end gap-2"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Confirming action button. Set <see cref="Destructive"/> to <c>true</c> for M3 error-role styling.</summary>
public sealed class MdAlertDialogAction : Component
{
    public string Variant { get; set; } = "filled";
    public string Size { get; set; } = "sm";
    public bool Destructive { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var cls = Destructive
            ? MdButton.Classes("filled", Size) + " !bg-m3-error !text-m3-on-error"
            : MdButton.Classes(Variant, Size);

        return new P.AlertDialogAction
        {
            ChildContent = ChildContent,
            Attributes = Variant == "none" && !Destructive
                ? [Attr("data-slot", "md-alert-dialog-action"), .. Attributes]
                : [Attr("data-slot", "md-alert-dialog-action"), Class(cls), .. Attributes],
        }.Render();
    }
}

/// <summary>Cancel button that receives initial focus when the alert dialog opens.</summary>
public sealed class MdAlertDialogCancel : Component
{
    public string Variant { get; set; } = "text";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AlertDialogCancel
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-alert-dialog-cancel"), .. Attributes]
            : [Attr("data-slot", "md-alert-dialog-cancel"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

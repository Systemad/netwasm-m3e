using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive menu powered by <c>NwUi.Primitives</c> <c>Menu</c>.
/// Supports <c>standard</c> (<c>surface-container</c>) and <c>vibrant</c> (<c>tertiary-container</c>) tones.
/// </summary>
public sealed class MdMenu : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Menu
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-menu"), .. Attributes],
    }.Render();
}

/// <summary>Trigger button that toggles the parent <see cref="MdMenu"/>.</summary>
public sealed class MdMenuTrigger : Component
{
    public string Variant { get; set; } = "tonal";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.MenuTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-menu-trigger"), .. Attributes]
            : [Attr("data-slot", "md-menu-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Popover surface listing <see cref="MdMenuItem"/> entries.</summary>
public sealed class MdMenuContent : Component
{
    public static class Variants
    {
        public const string Standard = "standard";
        public const string Vibrant = "vibrant";
    }

    public string Variant { get; set; } = Variants.Standard;
    public string Side { get; set; } = "bottom";
    public string Align { get; set; } = "start";
    public double SideOffset { get; set; } = 6;
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var tone = Variant == Variants.Vibrant
            ? "bg-m3-tertiary-container text-m3-on-tertiary-container"
            : "bg-m3-surface-container text-m3-on-surface";

        return new P.MenuContent
        {
            Side = Side,
            Align = Align,
            SideOffset = SideOffset,
            CollisionPadding = 8,
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-menu-content"),
                Attr("data-variant", Variant == Variants.Vibrant ? Variants.Vibrant : Variants.Standard),
                Class(
                    "min-w-44 overflow-x-hidden overflow-y-auto rounded-m3-md p-1.5 shadow-m3-2 outline-hidden " +
                    "not-open:hidden opacity-0 transition-[opacity,translate,scale] duration-200 ease-m3-fast-spatial " +
                    "open:opacity-100 open:scale-100 starting:open:opacity-0 starting:open:scale-95 data-[side=bottom]:starting:open:-translate-y-1.5 data-[side=top]:starting:open:translate-y-1.5 motion-reduce:transition-none " + tone),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Interactive row inside <see cref="MdMenuContent"/>.</summary>
public sealed class MdMenuItem : Component
{
    public Action<P.MenuSelectEventArgs>? OnSelect { get; set; }
    public Prop<bool> Disabled { get; set; } = false;
    public string? TextValue { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.MenuItem
    {
        OnSelect = OnSelect,
        Disabled = Disabled,
        TextValue = TextValue,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-menu-item"),
            Class(
                "relative flex w-full cursor-pointer items-center gap-3 rounded-m3-sm px-3 py-2.5 text-sm font-medium outline-hidden select-none " +
                "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/10 data-[highlighted]:bg-m3-on-surface/10 data-[disabled]:pointer-events-none data-[disabled]:opacity-38 [&>svg]:size-4 [&>svg]:shrink-0"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Section heading inside <see cref="MdMenuContent"/>.</summary>
public sealed class MdMenuLabel : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.MenuLabel
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-menu-label"), Class("px-3 py-1.5 text-xs font-semibold text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Horizontal divider between menu groups.</summary>
public sealed class MdMenuSeparator : Component
{
    protected override Node Build() => new P.MenuSeparator
    {
        Attributes = [Attr("data-slot", "md-menu-separator"), Class("my-1 h-px bg-m3-outline-variant/70"), .. Attributes],
    }.Render();
}

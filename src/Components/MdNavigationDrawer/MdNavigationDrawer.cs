using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive modal navigation drawer powered by <c>NwUi.Primitives</c> native <c>&lt;dialog&gt;</c>.
/// Compose with <see cref="MdNavigationDrawerTrigger"/>, <see cref="MdNavigationDrawerContent"/>,
/// <see cref="MdNavigationDrawerHeader"/>, <see cref="MdNavigationDrawerTitle"/>, <see cref="MdNavigationDrawerItem"/>,
/// and <see cref="MdNavigationDrawerClose"/>.
/// </summary>
public sealed class MdNavigationDrawer : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Dialog
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-navigation-drawer"), .. Attributes],
    }.Render();
}

/// <summary>Button that opens the parent <see cref="MdNavigationDrawer"/>.</summary>
public sealed class MdNavigationDrawerTrigger : Component
{
    public string Variant { get; set; } = "tonal";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-navigation-drawer-trigger"), .. Attributes]
            : [Attr("data-slot", "md-navigation-drawer-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Sliding M3 navigation drawer panel (<c>rounded-e-m3-lg</c>, <c>surface-container-low</c>).</summary>
public sealed class MdNavigationDrawerContent : Component
{
    public static class Sides
    {
        public const string Start = "start";
        public const string End = "end";
    }

    /// <summary>Side to slide in from: <c>start</c> (default) or <c>end</c>. Follows <c>dir</c>.</summary>
    public string Side { get; set; } = Sides.Start;

    public Prop<bool> CloseOnBackdrop { get; set; } = true;
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var sideClasses = Side == Sides.End
            ? "ms-auto me-0 rounded-s-m3-lg border-s translate-x-full rtl:-translate-x-full open:translate-x-0 rtl:open:translate-x-0 starting:open:translate-x-full rtl:starting:open:-translate-x-full"
            : "me-auto ms-0 rounded-e-m3-lg border-e -translate-x-full rtl:translate-x-full open:translate-x-0 rtl:open:translate-x-0 starting:open:-translate-x-full rtl:starting:open:translate-x-full";

        return new P.DialogContent
        {
            CloseOnBackdrop = CloseOnBackdrop,
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-navigation-drawer-content"),
                Attr("data-side", Side == Sides.End ? Sides.End : Sides.Start),
                Class(
                    "my-0 flex-col gap-1 h-dvh max-h-none w-80 max-w-[85vw] border-m3-outline-variant/60 bg-m3-surface-container-low p-3 text-m3-on-surface shadow-m3-3 outline-hidden " +
                    "not-open:hidden open:flex transition-[translate,display,overlay] transition-discrete duration-350 ease-[cubic-bezier(0.2,0,0,1)] " +
                    "backdrop:bg-m3-scrim/45 backdrop:opacity-0 backdrop:transition-[opacity,display,overlay] backdrop:transition-discrete backdrop:duration-200 backdrop:ease-m3-default-effects open:backdrop:opacity-100 starting:open:backdrop:opacity-0 " +
                    "motion-reduce:transition-none motion-reduce:backdrop:transition-none " + sideClasses),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Header region inside <see cref="MdNavigationDrawerContent"/>.</summary>
public sealed class MdNavigationDrawerHeader : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Div(
        Attr("data-slot", "md-navigation-drawer-header"),
        Splat(Attributes, "flex items-center justify-between gap-2 px-4 py-3"),
        ChildContent is null ? Spread() : ChildContent);
}

/// <summary>Accessible title for <see cref="MdNavigationDrawerContent"/>.</summary>
public sealed class MdNavigationDrawerTitle : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogTitle
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-navigation-drawer-title"), Class("text-base font-medium text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Interactive pill destination row inside a navigation drawer.</summary>
public sealed class MdNavigationDrawerItem : Component
{
    public Prop<bool> Active { get; set; } = false;
    public Prop<bool> Disabled { get; set; } = false;
    public Action? OnClick { get; set; }
    public Slot? Leading { get; set; }
    public Slot? Trailing { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => Button(
        Attr("type", "button"),
        Attr("data-slot", "md-navigation-drawer-item"),
        Attr("data-active", () => Active.Value ? "true" : "false"),
        Attr("aria-current", () => Active.Value ? "page" : null),
        Attr("disabled", () => Disabled.Value ? "" : null),
        On("click", () => { if (!Disabled.Value) OnClick?.Invoke(); }),
        Attr("class", () =>
            "flex h-14 w-full cursor-pointer items-center gap-3 rounded-[28px] px-4 text-sm font-medium outline-none select-none " +
            "transition-colors duration-150 ease-m3-fast-effects focus-visible:ring-2 focus-visible:ring-m3-primary " +
            "disabled:pointer-events-none disabled:opacity-38 " +
            (Active.Value
                ? "bg-m3-secondary-container text-m3-on-secondary-container"
                : "text-m3-on-surface-variant hover:bg-m3-on-surface/8 hover:text-m3-on-surface")),
        Splat(Attributes),
        Leading is null ? Spread() : Span(Class("inline-flex shrink-0 items-center [&>svg]:size-5"), Leading),
        Span(Class("min-w-0 flex-1 truncate text-start"), ChildContent is null ? Spread() : ChildContent),
        Trailing is null ? Spread() : Span(Class("shrink-0"), Trailing));
}

/// <summary>Button that closes the parent <see cref="MdNavigationDrawer"/>.</summary>
public sealed class MdNavigationDrawerClose : Component
{
    public string Variant { get; set; } = "text";
    public string Size { get; set; } = "xs";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.DialogClose
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-navigation-drawer-close"), .. Attributes]
            : [Attr("data-slot", "md-navigation-drawer-close"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

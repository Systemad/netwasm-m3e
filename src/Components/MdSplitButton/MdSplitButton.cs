using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive split button pairing a primary action button with a chevron menu trigger powered by <c>NwUi.Primitives</c> <c>Menu</c>.
/// </summary>
public sealed class MdSplitButton : Component
{
    public static class Variants
    {
        public const string Filled = "filled";
        public const string Tonal = "tonal";
        public const string Elevated = "elevated";
        public const string Outlined = "outlined";
    }

    public string Variant { get; set; } = Variants.Filled;
    public Prop<bool> Disabled { get; set; } = false;
    public string MenuAriaLabel { get; set; } = "More options";
    public Action? OnClick { get; set; }

    /// <summary>Primary leading action content.</summary>
    public Slot? Leading { get; set; }

    /// <summary>Dropdown menu items (<see cref="MdMenuItem"/>, <see cref="MdMenuSeparator"/>).</summary>
    public Slot? MenuItems { get; set; }

    protected override Node Build()
    {
        var tone = Variant switch
        {
            Variants.Tonal => "bg-m3-secondary-container text-m3-on-secondary-container",
            Variants.Elevated => "bg-m3-surface-container-low text-m3-primary shadow-m3-1",
            Variants.Outlined => "border border-m3-outline-variant bg-transparent text-m3-on-surface-variant",
            _ => "bg-m3-primary text-m3-on-primary",
        };

        var shared =
            "inline-flex h-10 shrink-0 cursor-pointer items-center justify-center gap-2 font-medium text-sm outline-none select-none " +
            "transition-[border-radius,background-color,opacity] duration-350 ease-m3-fast-spatial motion-reduce:transition-none " +
            "focus-visible:ring-2 focus-visible:ring-m3-primary focus-visible:ring-offset-2 focus-visible:ring-offset-m3-surface " +
            "disabled:pointer-events-none disabled:opacity-38 hover:opacity-92 " + tone;

        return Div(
            Attr("data-slot", "md-split-button"),
            Attr("data-variant", Variant),
            Splat(Attributes, "inline-flex items-center gap-0.5"),
            Button(
                Attr("type", "button"),
                Attr("data-slot", "md-split-button-action"),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Class(shared + " rounded-s-[20px] rounded-e-m3-xs active:rounded-s-m3-sm px-5"),
                On("click", () => { if (!Disabled.Value) OnClick?.Invoke(); }),
                Leading is null ? Spread() : Leading),
            new P.Menu
            {
                ChildContent = new Slot(() => Spread(
                    new P.MenuTrigger
                    {
                        ChildContent = new Slot(() => SvgEl("svg",
                            Attr("aria-hidden", "true"),
                            Attr("viewBox", "0 0 24 24"),
                            Class("size-4 fill-none stroke-current transition-transform duration-350 ease-m3-fast-spatial group-data-[state=open]/md-split-trigger:rotate-180"),
                            Attr("stroke-width", "2"),
                            Attr("stroke-linecap", "round"),
                            Attr("stroke-linejoin", "round"),
                            SvgEl("path", Attr("d", "m6 9 6 6 6-6")))),
                        Attributes =
                        [
                            Attr("data-slot", "md-split-button-trigger"),
                            Attr("aria-label", MenuAriaLabel),
                            Attr("disabled", () => Disabled.Value ? "" : null),
                            Class("group/md-split-trigger " + shared + " w-11 rounded-s-m3-xs rounded-e-[20px] data-[state=open]:rounded-[20px]"),
                        ],
                    },
                    new MdMenuContent
                    {
                        Align = "end",
                        ChildContent = MenuItems,
                    })),
            });
    }
}

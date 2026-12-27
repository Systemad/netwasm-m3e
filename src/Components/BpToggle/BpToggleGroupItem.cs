using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>Shared reactive context propagated from <see cref="BpToggleGroup"/> to descendant <see cref="BpToggleGroupItem"/> buttons.</summary>
internal sealed class ToggleGroupContext
{
    internal static readonly Context<ToggleGroupContext?> Current = new("NetWasmBlueprint.BpToggleGroup.Context", null);

    private readonly Func<string> getType;
    private readonly Func<string> getVariant;
    private readonly Func<string> getSize;
    private readonly Func<string> getOrientation;
    private readonly Func<bool> getDisabled;
    private readonly Func<string, bool> isPressed;
    private readonly Action<string> toggle;

    internal ToggleGroupContext(
        Func<string> getType,
        Func<string> getVariant,
        Func<string> getSize,
        Func<string> getOrientation,
        Func<bool> getDisabled,
        Func<string, bool> isPressed,
        Action<string> toggle)
    {
        this.getType = getType;
        this.getVariant = getVariant;
        this.getSize = getSize;
        this.getOrientation = getOrientation;
        this.getDisabled = getDisabled;
        this.isPressed = isPressed;
        this.toggle = toggle;
    }

    internal string Type => getType();

    internal string Variant => getVariant();

    internal string Size => getSize();

    internal string Orientation => getOrientation();

    internal bool Disabled => getDisabled();

    internal bool IsPressed(string value) => isPressed(value);

    internal void BpToggle(string value) => toggle(value);
}

/// <summary>
/// A toggle button item belonging to a <see cref="BpToggleGroup"/>. Inherits visual variant, size, orientation, and disabled state
/// from the parent group and toggles single or multiple selection when clicked.
/// </summary>
public sealed class BpToggleGroupItem : Component
{
    /// <summary>The unique value represented by this toggle item within its parent <see cref="BpToggleGroup"/>.</summary>
    public Prop<string> Value { get; set; } = "";

    /// <summary>Whether this individual toggle item is disabled. Also disabled when the parent <see cref="BpToggleGroup"/> is disabled.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>The content rendered inside the toggle item button.</summary>
    public Slot? ChildContent { get; set; }

    /// <summary>The Tailwind utility classes for a toggle group item with the given variant, size, and orientation.</summary>
    public static string Classes(string? variant = "default", string? size = "default", string? orientation = "horizontal")
    {
        var normalizedVariant = BpToggle.NormalizeVariant(variant);
        var normalizedSize = BpToggle.NormalizeSize(size);
        var normalizedOrientation = BpToggleGroup.NormalizeOrientation(orientation);

        var baseClasses =
            "inline-flex min-w-0 shrink-0 cursor-pointer items-center justify-center gap-2 text-sm font-medium whitespace-nowrap transition-[color,box-shadow] outline-none select-none " +
            "hover:bg-muted hover:text-muted-foreground " +
            "focus:z-10 focus-visible:z-10 focus-visible:border-ring focus-visible:ring-[3px] focus-visible:ring-ring/50 " +
            "disabled:pointer-events-none disabled:opacity-50 " +
            "data-[state=on]:bg-accent data-[state=on]:text-accent-foreground " +
            "aria-invalid:border-destructive aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 " +
            "[&_svg]:pointer-events-none [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4";

        var sizeClasses = normalizedSize switch
        {
            "sm" => "h-8 min-w-8 px-2",
            "lg" => "h-10 min-w-10 px-3",
            _ => "h-9 min-w-9 px-2.5",
        };

        var shapeAndVariantClasses = normalizedVariant switch
        {
            "outline" => normalizedOrientation == "vertical"
                ? "w-full rounded-none border border-input bg-transparent shadow-none hover:bg-accent hover:text-accent-foreground first:rounded-t-md last:rounded-b-md border-t-0 first:border-t"
                : "rounded-none border border-input bg-transparent shadow-none hover:bg-accent hover:text-accent-foreground first:rounded-s-md last:rounded-e-md border-s-0 first:border-s",
            _ => normalizedOrientation == "vertical"
                ? "w-full rounded-md bg-transparent"
                : "rounded-md bg-transparent",
        };

        return baseClasses + " " + sizeClasses + " " + shapeAndVariantClasses;
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        var ctx = Use(ToggleGroupContext.Current);

        return Html.Button(
            Attr("type", "button"),
            Attr("data-slot", "toggle-group-item"),
            Attr("data-value", () => Value.Value ?? ""),
            Attr("data-variant", () => CurrentVariant(ctx)),
            Attr("data-size", () => CurrentSize(ctx)),
            Attr("data-orientation", () => CurrentOrientation(ctx)),
            Attr("data-state", () => IsPressed(ctx) ? "on" : "off"),
            Attr("data-disabled", () => IsDisabled(ctx) ? "true" : null),
            Attr("aria-pressed", () => IsPressed(ctx) ? "true" : "false"),
            Attr("disabled", () => IsDisabled(ctx) ? "" : null),
            On("click", () => HandleClick(ctx)),
            Splat([
                Attr("class", () => Classes(CurrentVariant(ctx), CurrentSize(ctx), CurrentOrientation(ctx))),
                Splat(Attributes),
            ]),
            ChildContent is null ? Spread() : ChildContent);
    }

    private bool IsPressed(ToggleGroupContext? ctx)
    {
        var itemValue = Value.Value;
        return ctx is not null && !string.IsNullOrEmpty(itemValue) && ctx.IsPressed(itemValue);
    }

    private bool IsDisabled(ToggleGroupContext? ctx) => Disabled.Value || (ctx?.Disabled ?? false);

    private void HandleClick(ToggleGroupContext? ctx)
    {
        if (IsDisabled(ctx))
        {
            return;
        }

        var itemValue = Value.Value;
        if (ctx is not null && !string.IsNullOrEmpty(itemValue))
        {
            ctx.BpToggle(itemValue);
        }
    }

    private static string CurrentVariant(ToggleGroupContext? ctx) => ctx?.Variant ?? "default";

    private static string CurrentSize(ToggleGroupContext? ctx) => ctx?.Size ?? "default";

    private static string CurrentOrientation(ToggleGroupContext? ctx) => ctx?.Orientation ?? "horizontal";
}

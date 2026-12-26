using System;
using NetWasm.UI;
using NetWasm.UI.Dom;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// An accessible interactive star rating (<c>role="radiogroup"</c>) rendered with native
/// <c>&lt;button type="button" role="radio"&gt;</c> items and inline star <c>&lt;svg&gt;</c> icons, supporting
/// controlled or uncontrolled selection, clear-on-reclick, keyboard navigation, and read-only or disabled states.
/// </summary>
public sealed class Rating : Component
{
    /// <summary>Controlled rating value signal (<c>0..Max</c>). Omit to let <see cref="Rating"/> manage state from <see cref="DefaultValue"/>.</summary>
    public Signal<int>? Value { get; set; }

    /// <summary>Initial rating value used when <see cref="Value"/> is not supplied.</summary>
    public int DefaultValue { get; set; } = 0;

    /// <summary>Callback invoked when user interaction changes the rating value.</summary>
    public Action<int>? OnValueChange { get; set; }

    /// <summary>Number of star buttons to render, clamped to <c>1..10</c>. Read when the component builds.</summary>
    public int Max { get; set; } = 5;

    /// <summary>Star icon size variant: <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public Prop<string> Size { get; set; } = "default";

    /// <summary>Prevents user changes while remaining readable and focusable when <c>true</c>.</summary>
    public Prop<bool> ReadOnly { get; set; } = false;

    /// <summary>Disables all star buttons and blocks click and keyboard changes when <c>true</c>.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Allows clicking the currently selected star to clear the rating back to <c>0</c>.</summary>
    public Prop<bool> AllowClear { get; set; } = true;

    /// <summary>Accessible label applied to the <c>role="radiogroup"</c> container.</summary>
    public Prop<string> AriaLabel { get; set; } = "Rating";

    /// <summary>Clamps <paramref name="max"/> into the supported <c>1..10</c> star count range.</summary>
    public static int ClampMax(int max) => max < 1 ? 1 : (max > 10 ? 10 : max);

    /// <summary>Clamps <paramref name="value"/> into <c>0..ClampMax(max)</c>.</summary>
    public static int ClampValue(int value, int max = 5)
    {
        var safeMax = ClampMax(max);
        return value < 0 ? 0 : (value > safeMax ? safeMax : value);
    }

    /// <summary>Normalizes the size variant to <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public static string NormalizeSize(string? size) => size switch
    {
        "sm" => "sm",
        "lg" => "lg",
        _ => "default",
    };

    /// <summary>Returns <c>filled</c> when a rating above zero is selected, or <c>empty</c> otherwise.</summary>
    public static string GetState(int value, int max = 5) =>
        ClampValue(value, max) > 0 ? "filled" : "empty";

    /// <summary>The Tailwind classes for the root radiogroup container.</summary>
    public static string Classes(bool disabled = false, bool readOnly = false) =>
        "inline-flex items-center gap-1 select-none" +
        (disabled ? " opacity-50" : "") +
        (readOnly && !disabled ? " cursor-default" : "");

    /// <summary>The Tailwind classes for an individual star radio button.</summary>
    public static string ItemClasses(bool disabled = false, bool readOnly = false)
    {
        var baseClasses =
            "inline-flex items-center justify-center rounded-sm p-0.5 outline-none transition-transform " +
            "focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 motion-reduce:transition-none";

        if (disabled)
        {
            return baseClasses + " pointer-events-none cursor-not-allowed";
        }

        if (readOnly)
        {
            return baseClasses + " cursor-default";
        }

        return baseClasses + " cursor-pointer hover:scale-110 motion-reduce:hover:scale-100";
    }

    /// <summary>The Tailwind classes for an inline star <c>&lt;svg&gt;</c> icon.</summary>
    public static string IconClasses(string? size = "default", bool filled = false) =>
        (NormalizeSize(size) switch
        {
            "sm" => "size-4",
            "lg" => "size-8",
            _ => "size-6",
        }) +
        (filled
            ? " text-primary"
            : " text-muted-foreground/40");

    /// <inheritdoc />
    protected override Node Build()
    {
        var safeMax = ClampMax(Max);
        var active = Value ?? new Signal<int>(ClampValue(DefaultValue, safeMax));
        var hovered = new Signal<int>(0);
        var buttons = new Element[safeMax];

        int CurrentValue() => ClampValue(active.Value, safeMax);

        int PeekValue() => ClampValue(active.Peek(), safeMax);

        int DisplayValue() =>
            !Disabled.Value && !ReadOnly.Value && hovered.Value > 0
                ? hovered.Value
                : CurrentValue();

        void CommitValue(int next)
        {
            var clamped = ClampValue(next, safeMax);
            var previous = PeekValue();
            if (clamped == previous && active.Peek() == clamped)
            {
                return;
            }

            active.Value = clamped;
            OnValueChange?.Invoke(clamped);
        }

        void HandleItemClick(int index)
        {
            if (Disabled.Value || ReadOnly.Value)
            {
                return;
            }

            var current = PeekValue();
            var next = AllowClear.Value && current == index ? 0 : index;
            CommitValue(next);
        }

        void HandleKeyDown(DomEvent e)
        {
            if (Disabled.Value || ReadOnly.Value || e.Ctrl || e.Alt || e.Meta)
            {
                return;
            }

            var current = PeekValue();
            int next;
            switch (e.Key)
            {
                case "ArrowRight":
                case "ArrowUp":
                    next = current >= safeMax ? safeMax : current + 1;
                    break;
                case "ArrowLeft":
                case "ArrowDown":
                    if (current <= 0)
                    {
                        next = 0;
                    }
                    else
                    {
                        var floor = AllowClear.Value ? 0 : 1;
                        next = current - 1 < floor ? floor : current - 1;
                    }

                    break;
                case "Home":
                    next = 1;
                    break;
                case "End":
                    next = safeMax;
                    break;
                default:
                    return;
            }

            CommitValue(next);
            var focusIndex = next > 0 ? next - 1 : 0;
            buttons[focusIndex].Focus();
        }

        var items = new Content[safeMax];
        for (var i = 0; i < safeMax; i++)
        {
            var starValue = i + 1;
            var buttonIndex = i;
            var starLabel = starValue == 1 ? "1 star" : FormatSmallInt(starValue) + " stars";

            var button = Button(
                Type("button"),
                Attr("role", "radio"),
                Attr("data-slot", "rating-item"),
                Attr("data-value", FormatSmallInt(starValue)),
                Attr("data-state", () => starValue <= CurrentValue() ? "active" : "inactive"),
                Attr("data-highlighted", () => !Disabled.Value && !ReadOnly.Value && hovered.Value > 0 && starValue <= hovered.Value ? "true" : null),
                Attr("aria-label", starLabel),
                Attr("aria-checked", () => CurrentValue() == starValue ? "true" : "false"),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Attr("tabindex", () =>
                {
                    if (Disabled.Value)
                    {
                        return "-1";
                    }

                    var current = CurrentValue();
                    return (current == 0 && starValue == 1) || current == starValue ? "0" : "-1";
                }),
                Class(() => ItemClasses(Disabled.Value, ReadOnly.Value)),
                OnClick(() => HandleItemClick(starValue)),
                On("pointerenter", () =>
                {
                    if (!Disabled.Value && !ReadOnly.Value)
                    {
                        hovered.Value = starValue;
                    }
                }),
                SvgEl(
                    "svg",
                    Attr("xmlns", "http://www.w3.org/2000/svg"),
                    Attr("viewBox", "0 0 24 24"),
                    Attr("fill", () => starValue <= DisplayValue() ? "currentColor" : "none"),
                    Attr("stroke", "currentColor"),
                    Attr("stroke-width", "1.75"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    Attr("aria-hidden", "true"),
                    Attr("data-slot", "rating-icon"),
                    Attr("class", () => IconClasses(Size.Value, starValue <= DisplayValue())),
                    SvgEl("polygon", Attr("points", "12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"))));

            buttons[buttonIndex] = button;
            items[buttonIndex] = button;
        }

        return Div(
            Attr("role", "radiogroup"),
            Attr("data-slot", "rating"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-state", () => GetState(CurrentValue(), safeMax)),
            Attr("data-value", () => FormatSmallInt(CurrentValue())),
            Attr("data-max", FormatSmallInt(safeMax)),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Attr("data-readonly", () => ReadOnly.Value ? "true" : null),
            Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? "Rating" : AriaLabel.Value),
            Attr("aria-disabled", () => Disabled.Value ? "true" : null),
            Attr("aria-readonly", () => ReadOnly.Value ? "true" : null),
            On("keydown", HandleKeyDown, ListenerFlags.PreventDefaultKeys, "ArrowRight ArrowLeft ArrowUp ArrowDown Home End"),
            On("pointerleave", () => hovered.Value = 0),
            Splat([Class(() => Classes(Disabled.Value, ReadOnly.Value)), .. Attributes]),
            Spread(items));
    }

    private static string FormatSmallInt(int value) => value switch
    {
        0 => "0",
        1 => "1",
        2 => "2",
        3 => "3",
        4 => "4",
        5 => "5",
        6 => "6",
        7 => "7",
        8 => "8",
        9 => "9",
        10 => "10",
        _ => value < 0 ? "0" : "10",
    };
}

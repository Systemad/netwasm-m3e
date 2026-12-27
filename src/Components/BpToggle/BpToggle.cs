using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// A two-state native <c>&lt;button type="button"&gt;</c> toggle that can be either pressed (<c>on</c>) or unpressed (<c>off</c>),
/// supporting controlled and uncontrolled pressed state, visual variants (<c>default</c>, <c>outline</c>), and size presets (<c>sm</c>, <c>default</c>, <c>lg</c>).
/// </summary>
public sealed class BpToggle : Component
{
    private readonly Signal<bool> uncontrolledPressed = new(false);
    private bool initialized;

    /// <summary>Optional controlled pressed state signal.</summary>
    public Signal<bool>? Pressed { get; set; }

    /// <summary>Initial pressed state used when <see cref="Pressed"/> is not supplied.</summary>
    public bool DefaultPressed { get; set; }

    /// <summary>Callback invoked with the new pressed state when the user toggles the button.</summary>
    public Action<bool>? OnPressedChange { get; set; }

    /// <summary>Visual style variant: <c>default</c> or <c>outline</c>.</summary>
    public Prop<string> Variant { get; set; } = "default";

    /// <summary>Size preset: <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public Prop<string> Size { get; set; } = "default";

    /// <summary>Whether the toggle button is disabled and blocks user interaction.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>The content rendered inside the toggle button (typically an icon, text label, or both).</summary>
    public Slot? ChildContent { get; set; }

    private Signal<bool> PressedSignal => Pressed ?? uncontrolledPressed;

    /// <summary>Normalizes the visual variant to <c>default</c> or <c>outline</c>.</summary>
    public static string NormalizeVariant(string? variant) => variant == "outline" ? "outline" : "default";

    /// <summary>Normalizes the size preset to <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public static string NormalizeSize(string? size) => size switch
    {
        "sm" => "sm",
        "lg" => "lg",
        _ => "default",
    };

    /// <summary>The Tailwind utility classes for a toggle button with the given variant and size.</summary>
    public static string Classes(string? variant = "default", string? size = "default")
    {
        var baseClasses =
            "inline-flex cursor-pointer items-center justify-center gap-2 rounded-md text-sm font-medium whitespace-nowrap transition-[color,box-shadow] outline-none select-none " +
            "hover:bg-muted hover:text-muted-foreground " +
            "focus-visible:border-ring focus-visible:ring-[3px] focus-visible:ring-ring/50 " +
            "disabled:pointer-events-none disabled:opacity-50 " +
            "data-[state=on]:bg-accent data-[state=on]:text-accent-foreground " +
            "aria-invalid:border-destructive aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 " +
            "[&_svg]:pointer-events-none [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4";

        var variantClasses = NormalizeVariant(variant) switch
        {
            "outline" => "border border-input bg-transparent shadow-xs hover:bg-accent hover:text-accent-foreground",
            _ => "bg-transparent",
        };

        var sizeClasses = NormalizeSize(size) switch
        {
            "sm" => "h-8 min-w-8 px-1.5",
            "lg" => "h-10 min-w-10 px-2.5",
            _ => "h-9 min-w-9 px-2",
        };

        return baseClasses + " " + variantClasses + " " + sizeClasses;
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        if (!initialized)
        {
            initialized = true;
            if (Pressed is null)
            {
                uncontrolledPressed.Value = DefaultPressed;
            }
        }

        return Html.Button(
            Attr("type", "button"),
            Attr("data-slot", "toggle"),
            Attr("data-variant", () => NormalizeVariant(Variant.Value)),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-state", () => PressedSignal.Value ? "on" : "off"),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Attr("aria-pressed", () => PressedSignal.Value ? "true" : "false"),
            Attr("disabled", () => Disabled.Value ? "" : null),
            On("click", HandleClick),
            Splat([
                Attr("class", () => Classes(Variant.Value, Size.Value)),
                Splat(Attributes),
            ]),
            ChildContent is null ? Spread() : ChildContent);
    }

    private void HandleClick()
    {
        if (Disabled.Value)
        {
            return;
        }

        var signal = PressedSignal;
        var next = !signal.Peek();
        signal.Value = next;
        OnPressedChange?.Invoke(next);
    }
}

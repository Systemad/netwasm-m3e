using System;
using NetWasm.UI;
using NetWasm.UI.Forms;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// A native <c>&lt;input type="time"&gt;</c> control styled with Kit <c>Input</c> tokens, size variants
/// (<c>sm</c>, <c>default</c>, <c>lg</c>), controlled or uncontrolled value binding, optional
/// <see cref="Field{T}"/> integration, and <c>min</c>/<c>max</c>/<c>step</c> constraints.
/// </summary>
public sealed class TimeInput : Component
{
    /// <summary>Controlled time value signal in <c>HH:mm</c> or <c>HH:mm:ss</c> format. Omit for uncontrolled mode or <see cref="Field"/> binding.</summary>
    public Signal<string?>? Value { get; set; }

    /// <summary>Initial time value used in uncontrolled mode when neither <see cref="Value"/> nor <see cref="Field"/> is supplied.</summary>
    public string? DefaultValue { get; set; }

    /// <summary>Optional <see cref="Field{T}"/> for two-way form binding, validation attributes, and error state integration.</summary>
    public Field<string>? Field { get; set; }

    /// <summary>Callback invoked when user input or commit changes the time value (passes <c>null</c> when cleared).</summary>
    public Action<string?>? OnValueChange { get; set; }

    /// <summary>Size variant: <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public Prop<string> Size { get; set; } = "default";

    /// <summary>Optional inclusive minimum time attribute (for example <c>"09:00"</c>).</summary>
    public Prop<string?> Min { get; set; }

    /// <summary>Optional inclusive maximum time attribute (for example <c>"17:30"</c>).</summary>
    public Prop<string?> Max { get; set; }

    /// <summary>Optional step attribute in seconds (for example <c>"1"</c> for seconds or <c>"900"</c> for 15-minute increments).</summary>
    public Prop<string?> Step { get; set; }

    /// <summary>Disables interaction and prevents value updates when <c>true</c>.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Marks the input as invalid via <c>aria-invalid="true"</c> and destructive focus/border styling.</summary>
    public Prop<bool> Invalid { get; set; } = false;

    /// <summary>Normalizes the size variant to <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public static string NormalizeSize(string? size) => size switch
    {
        "sm" => "sm",
        "lg" => "lg",
        _ => "default",
    };

    /// <summary>Returns <c>filled</c> when <paramref name="value"/> contains a non-whitespace time string, or <c>empty</c> otherwise.</summary>
    public static string GetState(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "empty" : "filled";

    /// <summary>The Tailwind utility classes for the time input element for the given size variant.</summary>
    public static string Classes(string? size = "default") =>
        "flex w-full min-w-0 items-center justify-between rounded-md border border-input bg-transparent px-3 py-1 text-base shadow-xs outline-none transition-[color,box-shadow] selection:bg-primary selection:text-primary-foreground " +
        "dark:bg-input/30 dark:[color-scheme:dark] md:text-sm " +
        "focus:border-ring focus:ring-[3px] focus:ring-ring/50 " +
        "focus-visible:border-ring focus-visible:ring-[3px] focus-visible:ring-ring/50 " +
        "[&::-webkit-calendar-picker-indicator]:cursor-pointer [&::-webkit-calendar-picker-indicator]:opacity-70 hover:[&::-webkit-calendar-picker-indicator]:opacity-100 " +
        "aria-invalid:border-destructive aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 " +
        "disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 " +
        NormalizeSize(size) switch
        {
            "sm" => "h-8 px-2.5 text-xs md:text-xs",
            "lg" => "h-10 px-3.5 text-base",
            _ => "h-9",
        };

    /// <inheritdoc />
    protected override Node Build()
    {
        var field = Field;
        var signal = field is null ? (Value ?? new Signal<string?>(NormalizeEmpty(DefaultValue))) : null;

        string? ReadValue() => field is not null ? NormalizeEmpty(field.Value) : NormalizeEmpty(signal!.Value);

        string? PeekValue() => field is not null ? NormalizeEmpty(field.Peek()) : NormalizeEmpty(signal!.Peek());

        bool IsInvalid() => Invalid.Value || (field is not null && field.ShowError);

        void ApplyChange(DomEvent e)
        {
            if (Disabled.Value)
            {
                return;
            }

            var next = NormalizeEmpty(e.Value);
            var previous = PeekValue();
            if (string.Equals(previous, next, StringComparison.Ordinal))
            {
                return;
            }

            if (field is not null)
            {
                field.Value = next ?? "";
            }
            else
            {
                signal!.Value = next;
            }

            OnValueChange?.Invoke(next);
        }

        return Input(
            Type("time"),
            Attr("data-slot", "time-input"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-state", () => GetState(ReadValue())),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Attr("min", () => NormalizeEmpty(Min.Value)),
            Attr("max", () => NormalizeEmpty(Max.Value)),
            Attr("step", () => NormalizeEmpty(Step.Value)),
            Attr("disabled", () => Disabled.Value ? "" : null),
            Html.Value(() => ReadValue() ?? ""),
            OnInput(ApplyChange),
            OnChange(ApplyChange),
            field is not null ? Spread(FieldAttributes(field)) : Spread(),
            Attr("aria-invalid", () => IsInvalid() ? "true" : null),
            Splat([Class(() => Classes(Size.Value)), .. Attributes]));
    }

    private static string? NormalizeEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}

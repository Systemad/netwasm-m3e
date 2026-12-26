using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// An accessible numeric range slider wrapping a native <c>&lt;input type="range"&gt;</c> inside a styled visual track
/// with a logical inline-start filled bar, size variants (<c>sm</c>, <c>default</c>, <c>lg</c>), and optional value readout.
/// </summary>
public sealed class Slider : Component
{
    /// <summary>Controlled slider value signal. Omit to let <see cref="Slider"/> manage state from <see cref="DefaultValue"/>.</summary>
    public Signal<double>? Value { get; set; }

    /// <summary>Initial value used when <see cref="Value"/> is not supplied.</summary>
    public double DefaultValue { get; set; } = 0;

    /// <summary>Callback invoked when user input or commit changes the slider value.</summary>
    public Action<double>? OnValueChange { get; set; }

    /// <summary>Minimum allowed value (inclusive).</summary>
    public Prop<double> Min { get; set; } = 0;

    /// <summary>Maximum allowed value (inclusive).</summary>
    public Prop<double> Max { get; set; } = 100;

    /// <summary>Step increment between selectable values.</summary>
    public Prop<double> Step { get; set; } = 1;

    /// <summary>Disables interaction and applies muted visual styling when <c>true</c>.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Displays the formatted numeric value beside the track when <c>true</c>.</summary>
    public Prop<bool> ShowValue { get; set; } = false;

    /// <summary>Track and thumb size variant: <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public Prop<string> Size { get; set; } = "default";

    /// <summary>Optional accessible label applied to the underlying <c>&lt;input type="range"&gt;</c>.</summary>
    public Prop<string?> AriaLabel { get; set; }

    /// <summary>Optional form field name applied to the underlying <c>&lt;input type="range"&gt;</c>.</summary>
    public Prop<string?> Name { get; set; }

    /// <summary>Normalizes the size variant to <c>sm</c>, <c>default</c>, or <c>lg</c>.</summary>
    public static string NormalizeSize(string? size) => size switch
    {
        "sm" => "sm",
        "lg" => "lg",
        _ => "default",
    };

    /// <summary>Returns <c>disabled</c> when disabled or <c>active</c> when interactive.</summary>
    public static string GetState(bool disabled) => disabled ? "disabled" : "active";

    /// <summary>Computes the clamped value within <c>[Min, Max]</c>.</summary>
    public static double ClampValue(double value, double min = 0, double max = 100)
    {
        var safeMin = SafeMin(min);
        var safeMax = SafeMax(safeMin, max);
        if (double.IsNaN(value) || double.IsNegativeInfinity(value) || value < safeMin)
        {
            return safeMin;
        }

        if (double.IsPositiveInfinity(value) || value > safeMax)
        {
            return safeMax;
        }

        return value;
    }

    /// <summary>Computes the clamped fill percentage (0 to 100) for the given value and range bounds.</summary>
    public static double ComputePercentage(double value, double min = 0, double max = 100)
    {
        var safeMin = SafeMin(min);
        var safeMax = SafeMax(safeMin, max);
        var span = safeMax - safeMin;
        if (span <= 0)
        {
            return 0;
        }

        var clamped = ClampValue(value, safeMin, safeMax);
        return Math.Min(100.0, Math.Max(0.0, ((clamped - safeMin) / span) * 100.0));
    }

    /// <summary>Computes the inline <c>width: &lt;pct&gt;%</c> style for the filled range bar.</summary>
    public static string GetRangeStyle(double value, double min = 0, double max = 100) =>
        "width: " + FormatPercentage(ComputePercentage(value, min, max)) + "%";

    /// <summary>Parses a finite ASCII decimal number (optional sign, digits, optional decimal point and exponent) without globalization dependencies.</summary>
    public static bool TryParseInvariantDouble(string? text, out double result)
    {
        result = 0;
        if (text is null)
        {
            return false;
        }

        var start = 0;
        var end = text.Length;
        while (start < end && IsAsciiWhitespace(text[start]))
        {
            start++;
        }

        while (end > start && IsAsciiWhitespace(text[end - 1]))
        {
            end--;
        }

        if (start >= end)
        {
            return false;
        }

        var index = start;
        var negative = false;
        if (text[index] == '-')
        {
            negative = true;
            index++;
        }
        else if (text[index] == '+')
        {
            index++;
        }

        var value = 0.0;
        var hasDigits = false;
        while (index < end && text[index] >= '0' && text[index] <= '9')
        {
            hasDigits = true;
            value = (value * 10.0) + (text[index] - '0');
            index++;
        }

        if (index < end && text[index] == '.')
        {
            index++;
            var factor = 0.1;
            while (index < end && text[index] >= '0' && text[index] <= '9')
            {
                hasDigits = true;
                value += (text[index] - '0') * factor;
                factor *= 0.1;
                index++;
            }
        }

        if (!hasDigits)
        {
            return false;
        }

        if (index < end && (text[index] == 'e' || text[index] == 'E'))
        {
            index++;
            var expNegative = false;
            if (index < end && (text[index] == '-' || text[index] == '+'))
            {
                expNegative = text[index] == '-';
                index++;
            }

            var exp = 0;
            var hasExpDigits = false;
            while (index < end && text[index] >= '0' && text[index] <= '9')
            {
                hasExpDigits = true;
                if (exp < 1000)
                {
                    exp = (exp * 10) + (text[index] - '0');
                }

                index++;
            }

            if (!hasExpDigits)
            {
                return false;
            }

            value *= Math.Pow(10.0, expNegative ? -exp : exp);
        }

        if (index != end || double.IsNaN(value) || double.IsInfinity(value))
        {
            return false;
        }

        result = negative && value != 0.0 ? -value : value;
        return true;
    }

    /// <summary>Formats a finite number using an ASCII minus sign and decimal point without globalization dependencies.</summary>
    public static string FormatNumber(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return "0";
        }

        var negative = value < 0;
        var abs = negative ? -value : value;
        if (abs > 900_000_000_000_000.0)
        {
            return (negative ? "-" : "") + FormatUnsignedLong((ulong)Math.Round(abs, MidpointRounding.AwayFromZero));
        }

        var scaled = (ulong)Math.Round(abs * 10000.0, MidpointRounding.AwayFromZero);
        if (scaled == 0)
        {
            return "0";
        }

        var whole = scaled / 10000;
        var frac = (int)(scaled % 10000);
        var prefix = negative ? "-" : "";
        if (frac == 0)
        {
            return prefix + FormatUnsignedLong(whole);
        }

        var d0 = (char)('0' + (frac / 1000));
        var d1 = (char)('0' + ((frac / 100) % 10));
        var d2 = (char)('0' + ((frac / 10) % 10));
        var d3 = (char)('0' + (frac % 10));
        var len = 4;
        if (d3 == '0')
        {
            len = 3;
            if (d2 == '0')
            {
                len = 2;
                if (d1 == '0')
                {
                    len = 1;
                }
            }
        }

        var chars = new char[len];
        chars[0] = d0;
        if (len > 1)
        {
            chars[1] = d1;
        }

        if (len > 2)
        {
            chars[2] = d2;
        }

        if (len > 3)
        {
            chars[3] = d3;
        }

        return prefix + FormatUnsignedLong(whole) + "." + new string(chars);
    }

    /// <summary>The outer root container classes for the slider.</summary>
    public static string RootClasses() =>
        "group relative flex w-full items-center gap-3 select-none";

    /// <summary>The control wrapper classes sizing the interactive hit target for the given size variant.</summary>
    public static string ControlClasses(string? size = "default") =>
        "relative flex w-full grow items-center group-data-[disabled=true]:opacity-50 " +
        NormalizeSize(size) switch
        {
            "sm" => "h-5",
            "lg" => "h-7",
            _ => "h-6",
        };

    /// <summary>The visual track classes for the given size variant.</summary>
    public static string TrackClasses(string? size = "default") =>
        "pointer-events-none relative w-full overflow-hidden rounded-full bg-muted " +
        NormalizeSize(size) switch
        {
            "sm" => "h-1",
            "lg" => "h-2",
            _ => "h-1.5",
        };

    /// <summary>The filled range bar classes.</summary>
    public const string RangeClasses =
        "h-full rounded-full bg-primary";

    /// <summary>The native range input classes styling the interactive thumb and focus ring for the given size variant.</summary>
    public static string InputClasses(string? size = "default")
    {
        var thumbSize = NormalizeSize(size) switch
        {
            "sm" => "[&::-webkit-slider-thumb]:size-3.5 [&::-moz-range-thumb]:size-3.5",
            "lg" => "[&::-webkit-slider-thumb]:size-5 [&::-moz-range-thumb]:size-5",
            _ => "[&::-webkit-slider-thumb]:size-4 [&::-moz-range-thumb]:size-4",
        };

        return "absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none bg-transparent outline-none " +
            "disabled:pointer-events-none disabled:cursor-not-allowed " +
            "[&::-webkit-slider-runnable-track]:bg-transparent " +
            "[&::-webkit-slider-thumb]:appearance-none [&::-webkit-slider-thumb]:rounded-full [&::-webkit-slider-thumb]:border [&::-webkit-slider-thumb]:border-primary [&::-webkit-slider-thumb]:bg-background [&::-webkit-slider-thumb]:shadow-sm [&::-webkit-slider-thumb]:transition-shadow " +
            "[&::-moz-range-track]:bg-transparent " +
            "[&::-moz-range-thumb]:rounded-full [&::-moz-range-thumb]:border [&::-moz-range-thumb]:border-primary [&::-moz-range-thumb]:bg-background [&::-moz-range-thumb]:shadow-sm [&::-moz-range-thumb]:transition-shadow " +
            "focus-visible:[&::-webkit-slider-thumb]:ring-4 focus-visible:[&::-webkit-slider-thumb]:ring-ring/50 " +
            "focus-visible:[&::-moz-range-thumb]:ring-4 focus-visible:[&::-moz-range-thumb]:ring-ring/50 " +
            thumbSize;
    }

    /// <summary>The value readout text classes.</summary>
    public const string ValueClasses =
        "min-w-8 shrink-0 text-end text-sm font-medium text-muted-foreground tabular-nums";

    /// <inheritdoc />
    protected override Node Build()
    {
        var active = Value ?? new Signal<double>(DefaultValue);

        double ReadClamped() => ClampValue(active.Value, Min.Value, Max.Value);

        void ApplyChange(DomEvent e)
        {
            if (Disabled.Value)
            {
                return;
            }

            if (!TryParseInvariantDouble(e.Value, out var parsed))
            {
                return;
            }

            var next = ClampValue(parsed, Min.Value, Max.Value);
            var previous = ClampValue(active.Peek(), Min.Value, Max.Value);
            if (previous == next && active.Peek() == next)
            {
                return;
            }

            active.Value = next;
            OnValueChange?.Invoke(next);
        }

        return Div(
            Attr("data-slot", "slider"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-state", () => GetState(Disabled.Value)),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Splat([Class(RootClasses()), .. Attributes]),
            Div(
                Attr("data-slot", "slider-control"),
                Class(() => ControlClasses(Size.Value)),
                Div(
                    Attr("data-slot", "slider-track"),
                    Class(() => TrackClasses(Size.Value)),
                    Div(
                        Attr("data-slot", "slider-range"),
                        Class(RangeClasses),
                        Style(() => GetRangeStyle(ReadClamped(), Min.Value, Max.Value)))),
                Input(
                    Type("range"),
                    Attr("data-slot", "slider-input"),
                    Attr("min", () => FormatNumber(SafeMin(Min.Value))),
                    Attr("max", () => FormatNumber(SafeMax(SafeMin(Min.Value), Max.Value))),
                    Attr("step", () => FormatNumber(SafeStep(Step.Value))),
                    Attr("aria-valuemin", () => FormatNumber(SafeMin(Min.Value))),
                    Attr("aria-valuemax", () => FormatNumber(SafeMax(SafeMin(Min.Value), Max.Value))),
                    Attr("aria-valuenow", () => FormatNumber(ReadClamped())),
                    Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? null : AriaLabel.Value),
                    Attr("name", () => string.IsNullOrWhiteSpace(Name.Value) ? null : Name.Value),
                    Attr("disabled", () => Disabled.Value ? "" : null),
                    Html.Value(() => FormatNumber(ReadClamped())),
                    OnInput(ApplyChange),
                    OnChange(ApplyChange),
                    Class(() => InputClasses(Size.Value)))),
            When(
                () => ShowValue.Value,
                () => Span(
                    Attr("data-slot", "slider-value"),
                    Class(ValueClasses),
                    Text(() => FormatNumber(ReadClamped())))));
    }

    private static double SafeMin(double min) =>
        double.IsNaN(min) || double.IsInfinity(min) ? 0 : min;

    private static double SafeMax(double safeMin, double max) =>
        double.IsNaN(max) || double.IsInfinity(max) || max < safeMin ? safeMin : max;

    private static double SafeStep(double step) =>
        double.IsNaN(step) || double.IsInfinity(step) || step <= 0 ? 1 : step;

    private static string FormatPercentage(double pct)
    {
        var scaled = (ulong)Math.Round(Math.Min(100.0, Math.Max(0.0, pct)) * 100.0, MidpointRounding.AwayFromZero);
        var whole = scaled / 100;
        var frac = (int)(scaled % 100);
        if (frac == 0)
        {
            return FormatUnsignedLong(whole);
        }

        if (frac % 10 == 0)
        {
            return FormatUnsignedLong(whole) + "." + (char)('0' + (frac / 10));
        }

        var tens = (char)('0' + (frac / 10));
        var ones = (char)('0' + (frac % 10));
        return FormatUnsignedLong(whole) + "." + tens + ones;
    }

    private static string FormatUnsignedLong(ulong value)
    {
        if (value == 0)
        {
            return "0";
        }

        var buffer = new char[20];
        var pos = buffer.Length;
        while (value > 0)
        {
            buffer[--pos] = (char)('0' + (int)(value % 10));
            value /= 10;
        }

        return new string(buffer, pos, buffer.Length - pos);
    }

    private static bool IsAsciiWhitespace(char ch) =>
        ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n';
}

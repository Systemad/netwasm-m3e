using System;
using NetWasm.UI;
using NetWasm.UI.Forms;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 checkbox backed by a native <c>&lt;input type="checkbox"&gt;</c>,
/// so keyboard navigation, HTML forms, and <c>&lt;label for&gt;</c> work natively.
/// Supports <see cref="Checked"/> (<c>@bind-Checked</c>), <see cref="Field"/> (<c>NetWasm.UI.Forms</c>),
/// read-only reactive <see cref="CheckedValue"/> with <see cref="OnCheckedChange"/>, or uncontrolled <see cref="DefaultChecked"/>.
/// </summary>
public sealed class MdCheckbox : Component
{
    /// <summary>Controlled two-way checked signal.</summary>
    public Signal<bool>? Checked { get; set; }

    /// <summary>Optional reactive checked state when state is owned externally (e.g. a <see cref="SignalDictionary{TKey,TValue}"/>) and updated via <see cref="OnCheckedChange"/>.</summary>
    public Prop<bool>? CheckedValue { get; set; }

    /// <summary>Optional <c>NetWasm.UI.Forms</c> boolean field binding.</summary>
    public Field<bool>? Field { get; set; }

    /// <summary>Initial checked state when uncontrolled.</summary>
    public bool DefaultChecked { get; set; }

    /// <summary>Shows the M3 indeterminate dash state via the native DOM <c>indeterminate</c> property.</summary>
    public Prop<bool> Indeterminate { get; set; } = false;

    /// <summary>Applies M3 error container/outline tokens.</summary>
    public Prop<bool> Error { get; set; } = false;

    /// <summary>Disables interaction.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Callback invoked when the user toggles the checkbox.</summary>
    public Action<bool>? OnCheckedChange { get; set; }

    protected override Node Build()
    {
        var field = Field;
        var checkedValue = CheckedValue;
        var state = Checked ?? (field is null && checkedValue is null ? new Signal<bool>(DefaultChecked) : null);
        var indeterminate = Indeterminate;
        var error = Error;
        var disabled = Disabled;
        var onChange = OnCheckedChange;

        Func<bool> isChecked = field is not null
            ? () => field.Value
            : checkedValue is { } cv
                ? () => cv.Value
                : () => state!.Value;

        Func<string?> dataState = () => indeterminate.Value
            ? "indeterminate"
            : (isChecked() ? "checked" : "unchecked");

        Func<string> inputClasses = () =>
        {
            var err = error.Value;
            var colors = err
                ? "border-m3-error bg-transparent checked:border-m3-error checked:bg-m3-error indeterminate:border-m3-error indeterminate:bg-m3-error"
                : "border-m3-on-surface-variant bg-transparent checked:border-m3-primary checked:bg-m3-primary indeterminate:border-m3-primary indeterminate:bg-m3-primary";

            return "peer relative size-[18px] shrink-0 cursor-pointer appearance-none rounded-[2px] border-2 outline-none transition-[background-color,border-color] duration-150 ease-m3-fast-effects motion-reduce:transition-none " +
                   "focus-visible:ring-2 focus-visible:ring-m3-primary focus-visible:ring-offset-2 focus-visible:ring-offset-m3-surface " +
                   "disabled:cursor-not-allowed disabled:opacity-38 " + colors;
        };

        Func<string> stateLayerClasses = () =>
            "pointer-events-none absolute -inset-2.5 rounded-m3-full opacity-0 transition-opacity duration-150 ease-m3-fast-effects " +
            "peer-hover:opacity-[0.08] peer-focus-visible:opacity-[0.10] peer-disabled:opacity-0 " +
            (error.Value ? "bg-m3-error" : (isChecked() || indeterminate.Value ? "bg-m3-primary" : "bg-m3-on-surface"));

        Func<string> iconColor = () => error.Value ? "text-m3-on-error" : "text-m3-on-primary";

        return Span(
            Attr("data-slot", "md-checkbox-root"),
            Attr("data-state", dataState),
            Class("relative inline-flex size-[18px] shrink-0 items-center justify-center align-middle"),
            Html.Input(
                Type("checkbox"),
                Attr("data-slot", "md-checkbox"),
                Attr("data-state", dataState),
                Attr("aria-checked", () => indeterminate.Value ? "mixed" : (isChecked() ? "true" : "false")),
                Attr("disabled", () => disabled.Value ? "" : null),
                field is not null
                    ? Spread(Bind(field))
                    : Spread(
                        Html.Checked(isChecked),
                        OnChange(e =>
                        {
                            if (state is not null) state.Value = e.Checked;
                            onChange?.Invoke(e.Checked);
                        })),
                field is not null && onChange is not null ? OnChange(e => onChange(e.Checked)) : Spread(),
                NetWasm.UI.Attr.BoolProperty("indeterminate", () => indeterminate.Value),
                Attr("class", inputClasses),
                Splat(Attributes)),
            Span(Attr("aria-hidden", "true"), Attr("class", stateLayerClasses)),
            SvgEl("svg",
                Attr("viewBox", "0 0 24 24"),
                Attr("fill", "none"),
                Attr("stroke", "currentColor"),
                Attr("stroke-width", "3"),
                Attr("stroke-linecap", "round"),
                Attr("stroke-linejoin", "round"),
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none absolute size-3.5 opacity-0 transition-opacity duration-150 ease-m3-fast-effects peer-checked:opacity-100 peer-indeterminate:opacity-0 " + iconColor()),
                SvgEl("path", Attr("d", "M20 6 9 17l-5-5"))),
            SvgEl("svg",
                Attr("viewBox", "0 0 24 24"),
                Attr("fill", "none"),
                Attr("stroke", "currentColor"),
                Attr("stroke-width", "3"),
                Attr("stroke-linecap", "round"),
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none absolute size-3.5 opacity-0 transition-opacity duration-150 ease-m3-fast-effects peer-indeterminate:opacity-100 " + iconColor()),
                SvgEl("path", Attr("d", "M5 12h14"))));
    }
}

using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// Material Design 3 Expressive single-section collapsible disclosure with smooth height animation
/// and optional <see cref="PreviewLines"/> clamped preview (<c>...</c>) when collapsed.
/// </summary>
public sealed class MdCollapsible : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Optional plain text header title (alternative to <see cref="Trigger"/> slot).</summary>
    public Prop<string?> Title { get; set; }

    /// <summary>
    /// Optional number of preview lines (1–4) shown with an ellipsis (<c>...</c>) while collapsed.
    /// When <c>null</c>, the body collapses smoothly to 0 height.
    /// </summary>
    public Prop<int?> PreviewLines { get; set; }

    /// <summary>Optional custom trigger header slot (<c>&lt;template slot="Trigger"&gt;</c>).</summary>
    public Slot? Trigger { get; set; }

    /// <summary>Expandable body content.</summary>
    public Slot? ChildContent { get; set; }

    private Signal<bool>? localOpen;
    private Signal<bool> ActiveOpen => Open ?? (localOpen ??= new Signal<bool>(DefaultOpen));

    private void Toggle()
    {
        if (Disabled.Value) return;
        var next = !ActiveOpen.Peek();
        ActiveOpen.Value = next;
        OnOpenChange?.Invoke(next);
    }

    protected override Node Build()
    {
        var trigger = Trigger;
        var content = ChildContent;

        return Div(
            Attr("data-slot", "md-collapsible"),
            Attr("data-state", () => ActiveOpen.Value ? "open" : "closed"),
            Splat(Attributes,
                "group/md-collapsible flex w-full flex-col overflow-hidden rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low text-m3-on-surface " +
                "transition-[border-radius,background-color] duration-300 ease-[cubic-bezier(0.2,0,0,1)] " +
                "data-[state=open]:rounded-m3-lg data-[state=open]:bg-m3-surface-container motion-reduce:transition-none"),
            Button(
                Attr("type", "button"),
                Attr("data-slot", "md-collapsible-trigger"),
                Attr("aria-expanded", () => ActiveOpen.Value ? "true" : "false"),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Class(
                    "flex w-full cursor-pointer items-center justify-between gap-3 px-4 py-3.5 text-start text-sm font-medium outline-none " +
                    "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-m3-primary " +
                    "disabled:pointer-events-none disabled:opacity-38"),
                On("click", Toggle),
                Span(
                    Class("min-w-0 flex-1"),
                    trigger is not null
                        ? trigger
                        : Text(() => Title.Value ?? "")),
                SvgEl("svg",
                    Attr("aria-hidden", "true"),
                    Attr("viewBox", "0 0 24 24"),
                    Class("size-5 shrink-0 fill-none stroke-current text-m3-on-surface-variant transition-transform duration-250 ease-m3-fast-spatial group-data-[state=open]/md-collapsible:rotate-180 group-data-[state=open]/md-collapsible:text-m3-primary motion-reduce:transition-none"),
                    Attr("stroke-width", "2"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    SvgEl("path", Attr("d", "m6 9 6 6 6-6")))),
            Div(
                Attr("role", "region"),
                Attr("data-slot", "md-collapsible-content"),
                Attr("class", () =>
                {
                    var open = ActiveOpen.Value;
                    var lines = PreviewLines.Value;
                    if (lines is int n && n > 0)
                    {
                        var clamp = n switch
                        {
                            1 => "line-clamp-1",
                            2 => "line-clamp-2",
                            3 => "line-clamp-3",
                            _ => "line-clamp-4",
                        };
                        return "px-4 pb-4 text-sm leading-6 text-m3-on-surface-variant " + (open ? "" : clamp);
                    }

                    return "grid transition-[grid-template-rows,opacity] duration-300 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none " +
                           (open ? "grid-rows-[1fr] opacity-100" : "grid-rows-[0fr] opacity-0");
                }),
                Div(
                    Attr("class", () => PreviewLines.Value is int n && n > 0
                        ? "min-w-0"
                        : "overflow-hidden"),
                    Div(
                        Attr("class", () => PreviewLines.Value is int n && n > 0
                            ? ""
                            : "px-4 pb-4 text-sm leading-6 text-m3-on-surface-variant"),
                        content is null ? Spread() : content))));
    }
}

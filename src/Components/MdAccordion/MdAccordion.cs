using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive accordion powered by <c>NwUi.Primitives</c> <c>Accordion</c>.
/// Separated cards morph corners smoothly when expanded.
/// </summary>
public sealed class MdAccordion : Component
{
    public Signal<string?>? Value { get; set; }
    public string? DefaultValue { get; set; }
    public Action<string?>? OnValueChange { get; set; }
    public bool Collapsible { get; set; } = true;
    public bool Multiple { get; set; }
    public Prop<bool> Disabled { get; set; } = false;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Accordion
    {
        Value = Value,
        DefaultValue = DefaultValue,
        OnValueChange = OnValueChange,
        Collapsible = Collapsible,
        Multiple = Multiple,
        Disabled = Disabled,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-accordion"), Class("flex w-full flex-col gap-2"), .. Attributes],
    }.Render();
}

/// <summary>Single expandable card item inside an <see cref="MdAccordion"/>.</summary>
public sealed class MdAccordionItem : Component
{
    public string Value { get; set; } = "";
    public Prop<bool> Disabled { get; set; } = false;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AccordionItem
    {
        Value = Value,
        Disabled = Disabled,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-accordion-item"),
            Class(
                "overflow-hidden rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low text-m3-on-surface " +
                "transition-[border-radius,background-color,box-shadow] duration-300 ease-m3-default-spatial motion-reduce:transition-none " +
                "data-[state=open]:rounded-m3-lg data-[state=open]:bg-m3-surface-container-high data-[state=open]:shadow-m3-1"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Header button that toggles its parent <see cref="MdAccordionItem"/>.</summary>
public sealed class MdAccordionTrigger : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var content = ChildContent;
        return new P.AccordionTrigger
        {
            ChildContent = new Slot(() => new Content[]
            {
                Span(Class("min-w-0 flex-1 text-start"), content is null ? Spread() : content),
                SvgEl("svg",
                    Attr("aria-hidden", "true"),
                    Attr("viewBox", "0 0 24 24"),
                    Class("size-5 shrink-0 fill-none stroke-current text-m3-on-surface-variant transition-transform duration-250 ease-m3-fast-spatial group-data-[state=open]/md-acc-trigger:rotate-180 group-data-[state=open]/md-acc-trigger:text-m3-primary motion-reduce:transition-none"),
                    Attr("stroke-width", "2"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    SvgEl("path", Attr("d", "m6 9 6 6 6-6"))),
            }),
            Attributes =
            [
                Attr("data-slot", "md-accordion-trigger"),
                Class(
                    "group/md-acc-trigger flex w-full cursor-pointer items-center justify-between gap-3 px-5 py-4 text-sm font-medium outline-none " +
                    "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/8 data-[state=open]:text-m3-primary focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-m3-primary " +
                    "disabled:pointer-events-none disabled:opacity-38"),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Collapsible body inside an <see cref="MdAccordionItem"/>.</summary>
public sealed class MdAccordionContent : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.AccordionContent
    {
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-accordion-content"),
            Class("overflow-hidden px-5 pb-4 text-sm leading-6 text-m3-on-surface-variant data-[state=open]:animate-[m3-accordion-in_250ms_var(--m3-ease-default-spatial)] motion-reduce:animate-none"),
            .. Attributes,
        ],
    }.Render();
}

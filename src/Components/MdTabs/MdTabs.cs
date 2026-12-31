using System;
using System.Collections.Generic;
using System.Globalization;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

internal sealed class MdTabsStyleContext
{
    public static readonly Context<MdTabsStyleContext?> Current = new("MaterialExpressive.MdTabsStyle", null);

    public MdTabsStyleContext(
        Signal<string> activeValue,
        Func<string> variant,
        Func<bool> fullWidth,
        Func<string> headerPosition)
    {
        ActiveValue = activeValue;
        Variant = variant;
        FullWidth = fullWidth;
        HeaderPosition = headerPosition;
    }

    public Signal<string> ActiveValue { get; }
    public Func<string> Variant { get; }
    public Func<bool> FullWidth { get; }
    public Func<string> HeaderPosition { get; }
}

/// <summary>
/// Material Design 3 primary and secondary tab container backed by <see cref="P.Tabs"/>
/// for roving focus, LTR/RTL arrow-key navigation, and automatic ARIA tab/panel wiring.
/// Compose with <see cref="MdTabsList"/>, <see cref="MdTab"/>, and <see cref="MdTabPanel"/>.
/// </summary>
public sealed class MdTabs : Component
{
    /// <summary>Supported <see cref="Variant"/> values for <see cref="MdTabs"/>.</summary>
    public static class Variants
    {
        public const string Primary = "primary";
        public const string Secondary = "secondary";
    }

    /// <summary>Supported <see cref="HeaderPosition"/> values for <see cref="MdTabs"/>.</summary>
    public static class HeaderPositions
    {
        public const string Top = "top";
        public const string Bottom = "bottom";
    }

    /// <summary>Tab style variant: <c>primary</c> or <c>secondary</c>.</summary>
    public Prop<string> Variant { get; set; } = "primary";

    /// <summary>Stretches tabs equally across the full bar width.</summary>
    public Prop<bool> FullWidth { get; set; } = false;

    /// <summary>Positions the tab bar at the <c>top</c> (default) or <c>bottom</c>.</summary>
    public Prop<string> HeaderPosition { get; set; } = "top";

    /// <summary>Optional reading direction (<c>ltr</c> or <c>rtl</c>) for arrow-key navigation.</summary>
    public Prop<string?> Dir { get; set; }

    /// <summary>Controlled active tab value signal.</summary>
    public Signal<string?>? Value { get; set; }

    /// <summary>Initial active tab value when <see cref="Value"/> is not supplied.</summary>
    public string? DefaultValue { get; set; }

    /// <summary>Callback invoked when active tab changes.</summary>
    public Action<string?>? OnValueChange { get; set; }

    /// <summary><see cref="MdTabsList"/> and <see cref="MdTabPanel"/> children.</summary>
    public Slot? ChildContent { get; set; }

    /// <summary>Normalizes tab variant to <c>primary</c> or <c>secondary</c>.</summary>
    public static string NormalizeVariant(string? variant) => variant switch
    {
        "secondary" => "secondary",
        _ => "primary",
    };

    /// <summary>Normalizes header position to <c>top</c> or <c>bottom</c>.</summary>
    public static string NormalizeHeaderPosition(string? position) => position switch
    {
        "bottom" => "bottom",
        _ => "top",
    };

    protected override Node Build()
    {
        var externalValue = Value;
        var internalValue = new Signal<string>(externalValue?.Peek() ?? DefaultValue ?? "");
        if (externalValue is not null)
        {
            _ = new Effect(() =>
            {
                var next = externalValue.Value ?? "";
                if (internalValue.Peek() != next)
                {
                    internalValue.Value = next;
                }
            });
        }

        var variantProp = Variant;
        var fullWidthProp = FullWidth;
        var headerPosProp = HeaderPosition;

        Provide(MdTabsStyleContext.Current, new MdTabsStyleContext(
            internalValue,
            () => NormalizeVariant(variantProp.Value),
            () => fullWidthProp.Value,
            () => NormalizeHeaderPosition(headerPosProp.Value)));

        return new P.Tabs
        {
            Value = internalValue,
            DefaultValue = DefaultValue ?? "",
            Dir = Dir,
            OnValueChange = next =>
            {
                if (externalValue is not null && externalValue.Peek() != next)
                {
                    externalValue.Value = next;
                }
                OnValueChange?.Invoke(next);
            },
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-tabs"),
                Attr("data-variant", () => NormalizeVariant(variantProp.Value)),
                Attr("data-header-position", () => NormalizeHeaderPosition(headerPosProp.Value)),
                Attr("data-full-width", () => fullWidthProp.Value ? "true" : null),
                Attr("class", () => NormalizeHeaderPosition(headerPosProp.Value) == "bottom"
                    ? "flex w-full flex-col-reverse"
                    : "flex w-full flex-col"),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Horizontal tab bar inside an <see cref="MdTabs"/> container with a sliding M3 Expressive active indicator.</summary>
public sealed class MdTabsList : Component
{
    internal static readonly Context<MdTabsList?> Current = new("MaterialExpressive.MdTabsList", null);

    /// <summary>Enables horizontal overflow scrolling for many tabs.</summary>
    public Prop<bool> Scrollable { get; set; } = false;

    /// <summary><see cref="MdTab"/> items.</summary>
    public Slot? ChildContent { get; set; }

    private MdTabsStyleContext? tabs;
    private Element? listEl;
    private readonly Dictionary<string, Element> tabEls = new();
    private readonly Signal<bool> indicatorReady = new(false);
    private readonly Signal<bool> indicatorAnimate = new(false);
    private readonly Signal<double> indicatorOffset = new(0);
    private readonly Signal<double> indicatorWidth = new(0);

    internal bool IsScrollable => Scrollable.Value;
    internal bool HasSlidingIndicator => indicatorReady.Value;

    internal void RegisterTab(string val, Element el)
    {
        tabEls[val] = el;
        if (tabs is not null && tabs.ActiveValue.Peek() == val)
        {
            Scheduler.AfterFlush(() => MeasureIndicator(animate: indicatorReady.Value));
        }
    }

    internal void UnregisterTab(string val) => tabEls.Remove(val);

    private void MeasureIndicator(bool animate)
    {
        if (listEl is null || tabs is null) return;
        var active = tabs.ActiveValue.Peek();
        if (string.IsNullOrEmpty(active) || !tabEls.TryGetValue(active, out var activeEl))
        {
            indicatorReady.Value = false;
            return;
        }

        try
        {
            var listRect = listEl.GetRect();
            var tabRect = activeEl.GetRect();
            if (tabRect.Width <= 0) return;

            var isPrimary = tabs.Variant() == "primary";
            var width = isPrimary ? Math.Min(40.0, Math.Max(24.0, tabRect.Width * 0.5)) : tabRect.Width;
            var offset = (tabRect.X - listRect.X) + (isPrimary ? (tabRect.Width - width) / 2.0 : 0.0);

            indicatorAnimate.Value = animate && indicatorReady.Value;
            indicatorOffset.Value = offset;
            indicatorWidth.Value = width;
            indicatorReady.Value = true;
        }
        catch (NotSupportedException)
        {
            // Headless test renderer without DOM layout queries; active MdTab renders inline fallback indicator.
        }
    }

    protected override Node Build()
    {
        tabs = Use(MdTabsStyleContext.Current);
        Provide(Current, this);

        OnMount(() =>
        {
            _ = new Effect(() =>
            {
                _ = tabs?.ActiveValue.Value;
                Scheduler.AfterFlush(() => MeasureIndicator(animate: indicatorReady.Value));
            });
        });

        var scrollableProp = Scrollable;
        var children = ChildContent;

        var node = new P.TabList
        {
            ChildContent = new Slot(() => Spread(
                children is null ? Spread() : children,
                When(
                    () => indicatorReady.Value,
                    () => Span(
                        Attr("aria-hidden", "true"),
                        Attr("data-slot", "md-tab-indicator"),
                        Attr("class", IndicatorClasses),
                        Attr("style", IndicatorStyle))))),
            Attributes =
            [
                Attr("data-slot", "md-tabs-list"),
                Attr("data-scrollable", () => scrollableProp.Value ? "true" : null),
                Attr("class", () =>
                {
                    var borderClass = (tabs?.HeaderPosition() ?? "top") == "bottom"
                        ? "border-t border-m3-outline-variant"
                        : "border-b border-m3-outline-variant";
                    var overflowClass = scrollableProp.Value ? " overflow-x-auto" : " overflow-hidden";
                    return "relative flex w-full bg-m3-surface " + borderClass + overflowClass;
                }),
                .. Attributes,
            ],
        }.Render();
        listEl = node as Element;
        return node;
    }

    private string IndicatorClasses()
    {
        var isPrimary = (tabs?.Variant() ?? "primary") == "primary";
        var isBottom = (tabs?.HeaderPosition() ?? "top") == "bottom";
        var motion = indicatorAnimate.Value
            ? "transition-[transform,width] duration-250 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none"
            : "";

        if (!isPrimary)
        {
            return (isBottom ? "top-0 " : "bottom-0 ") + "pointer-events-none absolute h-0.5 bg-m3-primary " + motion;
        }

        return (isBottom ? "top-0 rounded-b-m3-full " : "bottom-0 rounded-t-m3-full ") +
               "pointer-events-none absolute h-[3px] bg-m3-primary " + motion;
    }

    private string IndicatorStyle() =>
        $"left:0;transform:translateX({Fmt(indicatorOffset.Value)}px);width:{Fmt(indicatorWidth.Value)}px";

    private static string Fmt(double value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}

/// <summary>Individual Material Design 3 tab button backed by <see cref="P.Tab"/>.</summary>
public sealed class MdTab : Component
{
    /// <summary>Tab identifier matched against <see cref="MdTabPanel.Value"/>.</summary>
    public Prop<string> Value { get; set; } = "";

    /// <summary>Disables selection and skips this tab during arrow-key navigation.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Optional icon slot rendered above the label for primary tabs or inline for secondary tabs.</summary>
    public Slot? Icon { get; set; }

    /// <summary>Tab label and optional inline icon.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var tabs = Use(MdTabsStyleContext.Current);
        var tabsList = Use(MdTabsList.Current);
        var val = Value.Value;
        var icon = Icon;
        var children = ChildContent;
        Element? tabEl = null;

        OnMount(() =>
        {
            if (tabEl is not null) tabsList?.RegisterTab(val, tabEl);
        });
        OnCleanup(() => tabsList?.UnregisterTab(val));

        Func<bool> isSelected = () => tabs is not null && tabs.ActiveValue.Value == val;
        Func<bool> isPrimary = () => (tabs?.Variant() ?? "primary") == "primary";
        Func<bool> isBottom = () => (tabs?.HeaderPosition() ?? "top") == "bottom";

        var node = new P.Tab
        {
            Value = val,
            Disabled = Disabled,
            ChildContent = new Slot(() => Spread(
                Span(
                    Attr("aria-hidden", "true"),
                    Class("pointer-events-none absolute inset-0 bg-current opacity-0 transition-opacity duration-150 ease-m3-fast-effects motion-reduce:transition-none group-hover/md-tab:opacity-[0.08] group-focus-visible/md-tab:opacity-[0.10] group-active/md-tab:opacity-[0.12]")),
                Span(
                    Attr("class", () =>
                    {
                        if (icon is not null)
                        {
                            return isPrimary()
                                ? "relative inline-flex flex-col items-center justify-center gap-1"
                                : "relative inline-flex flex-row items-center justify-center gap-2";
                        }
                        return "relative inline-flex flex-col items-center justify-center gap-1 sm:flex-row sm:gap-2 [&>svg]:size-5";
                    }),
                    icon is not null
                        ? Span(Attr("data-slot", "md-tab-icon"), Attr("aria-hidden", "true"), Class("inline-flex shrink-0 items-center justify-center [&>svg]:size-5"), icon)
                        : Spread(),
                    Span(Attr("data-slot", "md-tab-label"), Class("inline-flex items-center justify-center gap-1.5 [&>svg]:size-5"), children is null ? Spread() : children)),
                When(
                    () => isSelected() && !(tabsList?.HasSlidingIndicator ?? false),
                    () => Span(
                        Attr("aria-hidden", "true"),
                        Attr("data-slot", "md-tab-indicator"),
                        Attr("class", () =>
                        {
                            if (!isPrimary())
                            {
                                return isBottom()
                                    ? "pointer-events-none absolute inset-x-0 top-0 h-0.5 bg-m3-primary"
                                    : "pointer-events-none absolute inset-x-0 bottom-0 h-0.5 bg-m3-primary";
                            }
                            return isBottom()
                                ? "pointer-events-none absolute top-0 h-[3px] w-10 rounded-b-m3-full bg-m3-primary"
                                : "pointer-events-none absolute bottom-0 h-[3px] w-10 rounded-t-m3-full bg-m3-primary";
                        }))))),
            Attributes =
            [
                Attr("data-slot", "md-tab"),
                Attr("class", () =>
                {
                    var heightClass = icon is not null && isPrimary() ? "min-h-16" : "min-h-12";
                    var layoutClass = tabsList?.IsScrollable == true
                        ? "shrink-0 whitespace-nowrap"
                        : (tabs?.FullWidth() == true ? "flex-1" : "shrink-0");
                    return "group/md-tab relative flex " + heightClass + " " + layoutClass + " cursor-pointer items-center justify-center px-4 py-2 text-sm font-medium outline-none " +
                           "transition-colors duration-150 ease-m3-fast-effects focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-m3-primary " +
                           "disabled:pointer-events-none disabled:opacity-38 " +
                           (isSelected() ? "text-m3-primary" : "text-m3-on-surface-variant hover:text-m3-on-surface");
                }),
                .. Attributes,
            ],
        }.Render();
        tabEl = node as Element;
        return node;
    }
}

/// <summary>Tab panel content backed by <see cref="P.TabPanel"/> with automatic <c>aria-labelledby</c> wiring.</summary>
public sealed class MdTabPanel : Component
{
    /// <summary>Tab identifier matching its <see cref="MdTab.Value"/>.</summary>
    public Prop<string> Value { get; set; } = "";

    /// <summary>Panel content.</summary>
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var tabs = Use(MdTabsStyleContext.Current);
        return new P.TabPanel
        {
            Value = Value.Value,
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-tab-panel"),
                Attr("class", () => (tabs?.HeaderPosition() ?? "top") == "bottom"
                    ? "pb-4 text-sm text-m3-on-surface"
                    : "pt-4 text-sm text-m3-on-surface"),
                .. Attributes,
            ],
        }.Render();
    }
}

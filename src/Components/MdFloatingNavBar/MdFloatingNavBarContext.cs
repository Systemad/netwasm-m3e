using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;

namespace MaterialExpressive;

/// <summary>Shared state provided by <see cref="MdFloatingNavBar"/> to its <see cref="MdFloatingNavBarItem"/> children.</summary>
public sealed class MdFloatingNavBarContext
{
    public static readonly Context<MdFloatingNavBarContext?> Context = new("MaterialExpressive.MdFloatingNavBar", null);

    public Func<string> ActiveValue { get; }
    public Action<string> Select { get; }
    public Func<string> Variant { get; }
    public Func<string> Tone { get; }
    public Func<string> LabelMode { get; }
    public Func<string> Orientation { get; }
    public Func<bool> HasCustomWidth { get; }
    public Func<bool> ActiveIconOnly { get; }
    public Func<bool> Folded { get; }
    public Func<bool> PillActive { get; }
    public Action<string, Element> RegisterItem { get; }
    public Action<string> UnregisterItem { get; }

    public MdFloatingNavBarContext(
        Func<string> activeValue,
        Action<string> select,
        Func<string> variant,
        Func<string> tone,
        Func<string> labelMode,
        Func<string> orientation,
        Func<bool> hasCustomWidth,
        Func<bool> activeIconOnly,
        Func<bool> folded,
        Func<bool> pillActive,
        Action<string, Element> registerItem,
        Action<string> unregisterItem)
    {
        ActiveValue = activeValue;
        Select = select;
        Variant = variant;
        Tone = tone;
        LabelMode = labelMode;
        Orientation = orientation;
        HasCustomWidth = hasCustomWidth;
        ActiveIconOnly = activeIconOnly;
        Folded = folded;
        PillActive = pillActive;
        RegisterItem = registerItem;
        UnregisterItem = unregisterItem;
    }
}

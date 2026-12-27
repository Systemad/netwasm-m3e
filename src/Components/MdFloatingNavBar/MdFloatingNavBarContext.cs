using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;

namespace NetWasmBlueprint;

/// <summary>Shared state provided by <see cref="MdFloatingNavBar"/> to its <see cref="MdFloatingNavBarItem"/> children.</summary>
public sealed class MdFloatingNavBarContext
{
    public static readonly Context<MdFloatingNavBarContext?> Context = new("NetWasmBlueprint.MdFloatingNavBar", null);

    public Func<string> ActiveValue { get; }
    public Action<string> Select { get; }
    public Func<string> Tone { get; }
    public Func<string> LabelMode { get; }
    public Func<bool> ActiveIconOnly { get; }
    public Func<bool> PillActive { get; }
    public Action<string, Element> RegisterItem { get; }
    public Action<string> UnregisterItem { get; }

    public MdFloatingNavBarContext(
        Func<string> activeValue,
        Action<string> select,
        Func<string> tone,
        Func<string> labelMode,
        Func<bool> activeIconOnly,
        Func<bool> pillActive,
        Action<string, Element> registerItem,
        Action<string> unregisterItem)
    {
        ActiveValue = activeValue;
        Select = select;
        Tone = tone;
        LabelMode = labelMode;
        ActiveIconOnly = activeIconOnly;
        PillActive = pillActive;
        RegisterItem = registerItem;
        UnregisterItem = unregisterItem;
    }
}

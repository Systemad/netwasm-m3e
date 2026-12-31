using System;
using System.Collections.Generic;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace MaterialExpressive;

/// <summary>Single queued snackbar entry rendered inside <see cref="MdSnackbarStack"/>.</summary>
public sealed class MdSnackbarItem
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public string ActionLabel { get; set; } = "";
    public bool ShowClose { get; set; } = true;
    public Action? OnAction { get; set; }
}

/// <summary>
/// Reactive queue for displaying multiple stacked <see cref="MdSnackbar"/> notifications with optional auto-dismiss via native <c>Html.After</c>.
/// </summary>
public sealed class MdSnackbarQueue
{
    private int nextId;

    /// <summary>Maximum number of snackbars kept visible simultaneously (oldest are evicted when exceeded).</summary>
    public int MaxVisible { get; set; } = 4;

    /// <summary>Reactive list of active snackbars.</summary>
    public Signal<IReadOnlyList<MdSnackbarItem>> Items { get; } = new(Array.Empty<MdSnackbarItem>());

    /// <summary>Pushes a new snackbar onto the stack and returns its id.</summary>
    public int Push(string message, string actionLabel = "", bool showClose = true, Action? onAction = null, int autoDismissMs = 4500)
    {
        var id = ++nextId;
        var item = new MdSnackbarItem
        {
            Id = id,
            Message = message,
            ActionLabel = actionLabel,
            ShowClose = showClose,
            OnAction = onAction,
        };

        var current = Items.Peek();
        var next = new List<MdSnackbarItem>(current.Count + 1);
        var start = Math.Max(0, current.Count - Math.Max(1, MaxVisible) + 1);
        for (var i = start; i < current.Count; i++)
        {
            next.Add(current[i]);
        }
        next.Add(item);
        Items.Value = next;

        if (autoDismissMs > 0)
        {
            After(autoDismissMs, () => Dismiss(id));
        }

        return id;
    }

    /// <summary>Removes a specific snackbar by id.</summary>
    public void Dismiss(int id)
    {
        var current = Items.Peek();
        if (current.Count == 0) return;

        var next = new List<MdSnackbarItem>(current.Count);
        var removed = false;
        for (var i = 0; i < current.Count; i++)
        {
            if (current[i].Id == id)
            {
                removed = true;
                continue;
            }
            next.Add(current[i]);
        }

        if (removed)
        {
            Items.Value = next;
        }
    }

    /// <summary>Clears all visible snackbars.</summary>
    public void Clear()
    {
        if (Items.Peek().Count > 0)
        {
            Items.Value = Array.Empty<MdSnackbarItem>();
        }
    }
}

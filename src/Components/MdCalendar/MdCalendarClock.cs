// Adapted from NetWasm.UI.Kit (MIT License, https://github.com/matengo/NetWasm.UI.Kit) for Material Design 3 Expressive.
using System;

namespace MaterialExpressive;

/// <summary>What day it is, for every calendar and date picker.</summary>
public static class MdCalendarClock
{
    /// <summary>
    /// Today, where the user is. A NetWasm app has no time zone, so this is the date in UTC until you set it when the app
    /// starts, from the browser's <c>new Date().getTimezoneOffset()</c>.
    /// </summary>
    public static Func<DateTime> Today { get; set; } = () => DateTime.Today;
}
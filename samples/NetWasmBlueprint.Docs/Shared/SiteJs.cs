using System.Runtime.InteropServices.JavaScript;

namespace NetWasmBlueprint.Docs.Shared;

/// <summary>Browser helpers for syncing the active theme and color-scheme to <c>document.documentElement</c>.</summary>
internal static class SiteJs
{
    private const string Module = "blueprint.site";

    [JSImport("applyDocumentTheme", Module)]
    public static extern void ApplyDocumentTheme(bool dark, string style);
}

using System.Runtime.InteropServices.JavaScript;
using NetWasm.UI.Browser;

namespace MaterialExpressive.Docs;

public static partial class Program
{
    /// <summary>Called from wwwroot/app.mjs once the Wasm module is loaded.</summary>
    [JSExport("start")]
    public static void Start() => BrowserApp.Start(new App(), "#app");
}

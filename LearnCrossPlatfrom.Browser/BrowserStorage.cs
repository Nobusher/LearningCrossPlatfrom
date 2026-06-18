using System.Runtime.InteropServices.JavaScript;
namespace LearnCrossPlatfrom.Browser
{
    public partial class BrowserStorage
    {
        [JSImport("globalThis.localStorage.setItem")]
        internal static partial void SetItem(string key, string value);

        [JSImport("globalThis.localStorage.getItem")]
        internal static partial string? GetItem(string key);

        [JSImport("globalThis.localStorage.removeItem")]
        internal static partial void RemoveItem(string key);
        [JSImport("globalThis.console.log")]
        internal static partial void ConsoleLog(string message);
    }
}

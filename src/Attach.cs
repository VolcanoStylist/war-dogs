using System.Diagnostics;

namespace WARDOGSCheat.Loader;

internal static class Attach
{
    private const string Process = "wardogs";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}

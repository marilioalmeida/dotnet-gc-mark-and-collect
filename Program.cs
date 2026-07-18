using System.Runtime.CompilerServices;

// Companion code for the post "How a GC collection runs: mark, then sweep or compact".
//   EN: https://www.marilioalmeida.com/blog/how-a-collection-runs/
//   PT: https://www.marilioalmeida.com/pt/blog/como-uma-coleta-roda/
//
// Run with: dotnet run -c Release

static class Program
{
    static object? s_root;   // a static field is a GC root

    // Objects are created in NoInlining helpers that return only a weak reference,
    // so no strong local lingers in Main's frame and keeps them reachable.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference MakeRooted() { s_root = new object(); return new WeakReference(s_root); }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference MakeUnrooted() => new WeakReference(new object());

    static void Main()
    {
        var rooted = MakeRooted();       // reachable from the static root
        var unrooted = MakeUnrooted();   // reachable from nothing

        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine($"rooted (static) alive:  {rooted.IsAlive}");
        Console.WriteLine($"unrooted        alive:  {unrooted.IsAlive}");

        s_root = null;                   // drop the only root to the survivor
        GC.Collect();
        Console.WriteLine($"rooted after clearing:  {rooted.IsAlive}");
    }
}

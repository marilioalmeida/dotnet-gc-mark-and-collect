# GC mark phase & reachability — .NET sample

Runnable companion code for the post **"How a GC collection runs: mark, then sweep or compact"**.

- 🇺🇸 English — https://www.marilioalmeida.com/blog/how-a-collection-runs/
- 🇧🇷 Português — https://www.marilioalmeida.com/pt/blog/como-uma-coleta-roda/

## What it shows

Reachability decides survival. One object is rooted by a static field; another is
held only by a local that's dropped. After `GC.Collect()`, the rooted one is still
alive and the unrooted one is gone. Clear the static root and the survivor is
collected too — the mark phase keeps exactly what's reachable from a root.

## Run

```bash
dotnet run -c Release
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (9.0 or later).

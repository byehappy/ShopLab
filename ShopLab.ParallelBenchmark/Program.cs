using System.Diagnostics;
using ShopLab.Module;

var records = 300_000;
var data = MockSalesDataFactory.Generate(records);

Console.WriteLine($"Dataset: {records} records");
Console.WriteLine("Algorithm | Sequential (ms) | Parallel (ms) | Speedup");

Benchmark("TurnoverBySeller",
    () => ReportAlgorithms.TurnoverBySellerSequential(data),
    () => ReportAlgorithms.TurnoverBySellerParallel(data));

Benchmark("TurnoverByCategory",
    () => ReportAlgorithms.TurnoverByCategorySequential(data),
    () => ReportAlgorithms.TurnoverByCategoryParallel(data));

Benchmark("TopProductsByQuantity",
    () => ReportAlgorithms.TopProductsByQuantitySequential(data),
    () => ReportAlgorithms.TopProductsByQuantityParallel(data));

static void Benchmark(string name, Action sequential, Action parallel)
{
    var sw = Stopwatch.StartNew();
    sequential();
    sw.Stop();
    var sequentialMs = sw.ElapsedMilliseconds;

    sw.Restart();
    parallel();
    sw.Stop();
    var parallelMs = sw.ElapsedMilliseconds;

    var speedup = parallelMs == 0 ? 0d : (double)sequentialMs / parallelMs;
    Console.WriteLine($"{name} | {sequentialMs} | {parallelMs} | {speedup:F2}x");
}

using BenchmarkDotNet.Running;
using Llyr.Light.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(TypedDispatchBenchmarks).Assembly).Run(args);

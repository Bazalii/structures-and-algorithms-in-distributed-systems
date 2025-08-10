using BenchmarkDotNet.Running;
using Hashing.Benchmarks;

BenchmarkRunner.Run<PerfectHashingBenchmarks>();
BenchmarkRunner.Run<ExtendableHashingBenchmarks>();
BenchmarkRunner.Run<LshBenchmarks>();
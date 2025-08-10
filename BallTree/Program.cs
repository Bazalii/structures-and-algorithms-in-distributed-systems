using BallTree.Domain;
using BallTree.Visualisers;

var model = new KnnBallTreeClassifier();
Visualizer.Visualize(model);

// BenchmarkRunner.Run<Benchmarks>();
// CorrectnessTests.RunCorrectnessTest();
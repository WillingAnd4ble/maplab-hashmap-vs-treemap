using BenchmarkDotNet.Running;

// Run in Release (required for honest numbers):
//   dotnet run -c Release --project bench/MapLab.Bench              -> pick a benchmark from the menu
//   dotnet run -c Release --project bench/MapLab.Bench -- --filter '*Lookup*'
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

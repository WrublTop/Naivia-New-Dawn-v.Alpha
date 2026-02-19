using System;
using System.IO;
using BenchmarkDotNet.Attributes;
using C__Programming_Project;
using Microsoft.VSDiagnostics;

namespace C__Programming_Project.Benchmarks;
[CPUUsageDiagnoser]
public class ConsoleOperationsBenchmarks
{
    private (int Width, int Height) _cachedWindowSize;
    private string _blankLine = null !;
    [GlobalSetup]
    public void Setup()
    {
        _cachedWindowSize = (Console.WindowWidth, Console.WindowHeight);
        _blankLine = new string (' ', Console.WindowWidth);
    }

    [Benchmark(Baseline = true)]
    public bool WindowSizeChanged_Original()
    {
        // Original implementation - reads Console.WindowWidth and Console.WindowHeight every call
        return _cachedWindowSize.Width != Console.WindowWidth || _cachedWindowSize.Height != Console.WindowHeight;
    }

    [Benchmark]
    public (int, int) GetWindowSize_Original()
    {
        // Original implementation
        return (Console.WindowWidth, Console.WindowHeight);
    }

    [Benchmark]
    public bool TryWriteBlankRow_Original()
    {
        // Original implementation with try-catch
        try
        {
            Console.SetCursorPosition(0, 0);
            Console.Write(_blankLine);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }

    [Benchmark]
    public bool TryWriteBlankRow_WithValidation()
    {
        // Optimized with pre-validation instead of try-catch
        var row = 0;
        if (row < 0 || row >= Console.BufferHeight)
            return false;
        Console.SetCursorPosition(0, row);
        Console.Write(_blankLine);
        return true;
    }
}
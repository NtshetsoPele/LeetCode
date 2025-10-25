namespace LeetCode___Remove_Element___27;

[MemoryDiagnoser, RankColumn]
public class RemoveElementBenchmarks
{
    private int[]? _nums;
    private int _val;

    [GlobalSetup]
    public void Setup()
    {
        _nums =
            Enumerable
                .Range(0, 10_000_000)
                .Select(_ => Random.Shared.Next(0, 11))
                .ToArray();
        _val = 5;
    }

    [Benchmark]
    public int RemoveElementAttempt1() => RemoveElement.RemoveElementAttempt1(_nums!, _val);

    [Benchmark]
    public int RemoveElementAttempt2() => RemoveElement.RemoveElementAttempt2(_nums!, _val);

    [Benchmark]
    public int RemoveElementAttempt3() => RemoveElement.RemoveElementAttempt3(_nums!, _val);

    [Benchmark]
    public int RemoveElementAttempt4() => RemoveElement.RemoveElementAttempt4(_nums!, _val);
}
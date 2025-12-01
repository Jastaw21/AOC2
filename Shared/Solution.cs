using System.Numerics;

namespace Shared;

public interface IAnswer
{
    public void Print();
}

public class Answer<T>(T answer, int Part) : IAnswer
    where T : INumber<T>
{
    public T Value { get; } = answer;
    public int Part { get; } = Part;

    public void Print()
    {
        Console.WriteLine($"Part {Part} : {Value}");
    }
}

public class Solution
{
    protected Solution(int day_)
    {
        Day = day_;
        Data = new FileReader("Day" + day_);
    }

    public int Day { get; }

    protected FileReader Data { get; }

    protected virtual IAnswer Part1()
    {
        return new Answer<int>(0, 1);
    }

    protected virtual IAnswer Part2()
    {
        return new Answer<int>(0, 2);
    }

    public void Solve()
    {
        Part1().Print();
        Part2().Print();
    }
}
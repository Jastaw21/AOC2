using Shared;
using System.Text.RegularExpressions;
namespace _2025.Solutions;

public class IDRange
{
    public IDRange(string input)
    {
        var builtString = "";

        foreach (var character in input)
        {
            if (character == '-')
            {
                Min = long.Parse(builtString);
                builtString = "";
            }

            else
            {
                builtString += character;
            }
        }

        Max = long.Parse(builtString);
    }

    public bool RepeatsDigits()
    {
        var currentNumber = Min;

        while (currentNumber <= Max)
        {
            var numberString = currentNumber.ToString();

            // ignore odd length strings
            if (numberString.Length % 2 != 0)
            {
                currentNumber++;
                continue;
            }

            var halfwayIndex = numberString.Length / 2;
            var firstHalf = numberString[..halfwayIndex];
            var secondHalf = numberString[halfwayIndex..];

            if (firstHalf == secondHalf)
                return true;

            currentNumber++;
        }

        return false;
    }

    public int CountRepeatedDigits()
    {
        var currentNumber = Min;
        var repeatedCount = 0;

        while (currentNumber <= Max)
        {
            var numberString = currentNumber.ToString();

            // ignore odd length strings
            if (numberString.Length % 2 != 0)
            {
                currentNumber++;
                continue;
            }

            var halfwayIndex = numberString.Length / 2;
            var firstHalf = numberString[..halfwayIndex];
            var secondHalf = numberString[halfwayIndex..];

            if (firstHalf == secondHalf)
                repeatedCount++;

            currentNumber++;
        }

        return repeatedCount;
    }

    public long SumInvalidIDs()
    {
        var currentNumber = Min;
        long invalidIDSum = 0;

        while (currentNumber <= Max)
        {
            var numberString = currentNumber.ToString();

            // ignore odd length strings
            if (numberString.Length % 2 != 0)
            {
                currentNumber++;
                continue;
            }

            var halfwayIndex = numberString.Length / 2;
            var firstHalf = numberString[..halfwayIndex];
            var secondHalf = numberString[halfwayIndex..];

            if (firstHalf == secondHalf)
                invalidIDSum+= currentNumber;

            currentNumber++;
        }

        return invalidIDSum;
    }

    public long SumInvalidIDsOnRegex()
    {
        var currentNumber = Min;
        long invalidIDSum = 0;

        while (currentNumber <= Max)
        {
            var numberString = currentNumber.ToString();

            var isInvalid = Regex.IsMatch(numberString, @"^(\d+)\1+$");
            if (isInvalid)
                invalidIDSum += currentNumber;

            currentNumber++;
        }

        return invalidIDSum;
    }
    public long Min { get; }
    public long Max { get; }
}

public class Day2() : Solution(2)
{
    protected override IAnswer Part1()
    {
        long sum = 0;
        var data = Data.GetCommaSeperatedInput();
        foreach (var idRange in data)
        {
            var range = new IDRange(idRange);
            sum += range.SumInvalidIDs();
        }

        return new Answer<long>(sum, 1);
    }


    protected override IAnswer Part2()
    {
        long sum = 0;
        var data = Data.GetCommaSeperatedInput();
        foreach (var idRange in data)
        {
            var range = new IDRange(idRange);
            sum += range.SumInvalidIDsOnRegex();
        }

        return new Answer<long>(sum, 1);
    }
}
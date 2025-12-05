using Shared;

namespace _2025.Solutions;

public class BatteryBank
{
    public HashSet<int> DigitCombos { get; } = [];
    private List<int> Joltages { get; } = [];


    public BatteryBank(string batteryInput)
    {
        foreach (var character in batteryInput)
        {
            Joltages.Add(character - '0');
        }

        var index = 0;
        while (index < batteryInput.Length)
        {
            var subIndex = index + 1;
            while (subIndex < batteryInput.Length)
            {
                string comboString = "";
                comboString += batteryInput[index];
                comboString += batteryInput[subIndex];

                var couldAdd = DigitCombos.Add(int.Parse(comboString));
                subIndex++;
            }

            index++;
        }
    }

    public int MaxIntValue()
    {
        var sumList = DigitCombos.ToList();
        sumList.Sort();
        return sumList[^1];
    }

    public ulong MaxDigit(int numberOfDigits = 2)
    {
        
        var start = 0;
        ulong value = 0;

        for (int digit = 0; digit < numberOfDigits; digit++)
        {
            var end = Joltages.Count - (numberOfDigits - digit);
            var range = Joltages[start..(end + 1)];
            var bestDigit = range.Max();
            start = range.FindIndex(0,   i => i == bestDigit) + 1 + start;
            value = value * 10ul + Convert.ToUInt64(bestDigit);
        }

        return value;
    }
}

public class Day3() : Solution(3)
{
    protected override IAnswer Part1()
    {
        ulong joltageSum = 0;
        foreach (var inputLine in Data.RawData)
        {
            var batteryBank = new BatteryBank(inputLine);
            joltageSum += batteryBank.MaxDigit();
        }

        return new Answer<ulong>(joltageSum, 1);
    }


    protected override IAnswer Part2()
    {
        ulong joltageSum = 0;
        foreach (var inputLine in Data.RawData)
        {
            var batteryBank = new BatteryBank(inputLine);
            ulong result = batteryBank.MaxDigit(12);
            Console.WriteLine(result);
            joltageSum += result;
        }

        return new Answer<ulong>(joltageSum, 2);
    }
}
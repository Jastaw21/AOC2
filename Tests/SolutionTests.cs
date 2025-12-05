using System.Text.RegularExpressions;
using _2025.Solutions;

namespace Tests;

using Shared;

public class SolutionTests
{
    [Test]
    public void Day2RangeInit_2025()
    {
        var range = new IDRange("1-9");
        Assert.Multiple(() =>
        {
            Assert.That(range.Min, Is.EqualTo(1));
            Assert.That(range.Max, Is.EqualTo(9));
        });
    }

    [Test]
    public void Day2RangeContainsRepeatedDigits_2025()
    {
        Assert.That(new IDRange("11-22").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("95-115").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("998-1012").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("1188511880-1188511890").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("222220-222224").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("1698522-1698528").RepeatsDigits(), Is.False);
        Assert.That(new IDRange("446443-446449").RepeatsDigits(), Is.True);
        Assert.That(new IDRange("2121212118-2121212124").RepeatsDigits(), Is.False);
    }
    
    [Test]
    public void Day2RangeCountRepeatedDigits_2025()
    {
        Assert.That(new IDRange("11-22").CountRepeatedDigits(), Is.EqualTo(2));
        Assert.That(new IDRange("95-115").CountRepeatedDigits(), Is.EqualTo(1));
        Assert.That(new IDRange("998-1012").CountRepeatedDigits(), Is.EqualTo(1));
        Assert.That(new IDRange("1188511880-1188511890").CountRepeatedDigits(), Is.EqualTo(1));
        Assert.That(new IDRange("222220-222224").CountRepeatedDigits(), Is.EqualTo(1));
        Assert.That(new IDRange("1698522-1698528").CountRepeatedDigits(), Is.EqualTo(0));
        Assert.That(new IDRange("446443-446449").CountRepeatedDigits(), Is.EqualTo(1));
        Assert.That(new IDRange("2121212118-2121212124").CountRepeatedDigits(), Is.EqualTo(0));
    }

    [Test]
    public void Day2_2025Regex()
    {
        var regString = @"^(\d+)\1+$";
       
        Assert.That(Regex.IsMatch("1188511885", regString),Is.True);
        Assert.That(Regex.IsMatch("111", regString),Is.True);
        Assert.That(Regex.IsMatch("1010", regString),Is.True);
        Assert.That(Regex.IsMatch("222222", regString),Is.True);
        Assert.That(Regex.IsMatch("446446", regString),Is.True);
        Assert.That(Regex.IsMatch("38593859", regString),Is.True);
        Assert.That(Regex.IsMatch("38593859", regString),Is.True);
        Assert.That(Regex.IsMatch("824824824", regString),Is.True);
        
        Assert.That(Regex.IsMatch("118851311885", regString),Is.False);
        Assert.That(Regex.IsMatch("112111", regString),Is.False);
    }

    [Test]
    public void Day3_BatteryBankInit()
    {
        List<int> desiredCombos = [12, 13, 14, 23, 24, 34];
        Assert.That(new BatteryBank("1234").DigitCombos,Is.EqualTo(desiredCombos));
        
        List<int> desiredCombos2 = [19, 11, 91];
        Assert.That(new BatteryBank("191").DigitCombos,Is.EqualTo(desiredCombos2));
    }

    [Test]
    public void Day3_TestDemoCase()
    {
        var inputLine1 = "987654321111111";
        var inputLine2 = "811111111111119";
        var inputLine3 = "234234234234278";
        var inputLine4 = "818181911112111";
        
        Assert.That(new BatteryBank(inputLine1).MaxIntValue(), Is.EqualTo(98));
        Assert.That(new BatteryBank(inputLine2).MaxIntValue(), Is.EqualTo(89));
        Assert.That(new BatteryBank(inputLine3).MaxIntValue(), Is.EqualTo(78));
        Assert.That(new BatteryBank(inputLine4).MaxIntValue(), Is.EqualTo(92));
    }
    
    [Test]
    public void Day3_TestDemoCaseMethod2()
    {
        var inputLine1 = "987654321111112";
        var inputLine2 = "811111111111119";
        var inputLine3 = "234234234234278";
        var inputLine4 = "818181911112111";
        
        Assert.That(new BatteryBank(inputLine1).MaxDigit(), Is.EqualTo(98));
        Assert.That(new BatteryBank(inputLine2).MaxDigit(), Is.EqualTo(89));
        Assert.That(new BatteryBank(inputLine3).MaxDigit(), Is.EqualTo(78));
        Assert.That(new BatteryBank(inputLine4).MaxDigit(), Is.EqualTo(92));
    }
}
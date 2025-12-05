using Shared;

namespace Tests;

public class HelperTests
{
    [Test]
    public void WrapAroundSum()
    {
        var start = 8;
        var min = 0;
        var max = 10;

        var answer1 = AOC_Helpers.WraparoundSum(start, 3, min, max);
        Assert.That(answer1, Is.EqualTo(0));

        var answer10 = Shared.AOC_Helpers.WraparoundSum(start, 2, min, max);
        Assert.That(answer10, Is.EqualTo(10));

        Assert.That(AOC_Helpers.WraparoundSum(5, -10, 0, 99), Is.EqualTo(95));
        Assert.That(AOC_Helpers.WraparoundSum(95, 5, 0, 99), Is.EqualTo(0));
    }

    [Test]
    public void WrapCount()
    {
        // positive wraparounds work
        Assert.That(AOC_Helpers.WrapCount(95, 60, 0, 99), Is.EqualTo(1));
        Assert.That(AOC_Helpers.WrapCount(50, 1000, 0, 99), Is.EqualTo(10));
        Assert.That(AOC_Helpers.WrapCount(0, 22, 0, 10), Is.EqualTo(2));

        // non wrappers work
        Assert.That(AOC_Helpers.WrapCount(82, -30, 0, 99), Is.EqualTo(0));
        Assert.That(AOC_Helpers.WrapCount(0, 14, 0, 99), Is.EqualTo(0));

        // on the noses work
        Assert.That(AOC_Helpers.WrapCount(52, 48, 0, 99), Is.EqualTo(1));
        Assert.That(AOC_Helpers.WrapCount(52, 148, 0, 99), Is.EqualTo(2));

        // negative wraparounds work
        Assert.That(AOC_Helpers.WrapCount(50, -68, 0, 99), Is.EqualTo(1));
        Assert.That(AOC_Helpers.WrapCount(14, -82, 0, 99), Is.EqualTo(1));
        Assert.That(AOC_Helpers.WrapCount(50, -1000, 0, 99), Is.EqualTo(10));
    }

    [Test]
    public void TextBefore()
    {
        var testString = "Test-123";
        // finds sep
        Assert.That(AOC_Helpers.TextBefore(testString,'-'), Is.EqualTo("Test"));
        
        // non found sep is unmodified string
        Assert.That(AOC_Helpers.TextBefore(testString,'x'), Is.EqualTo(testString));
    }
    
    [Test]
    public void TextAfter()
    {
        var testString = "Test-123";
        Assert.That(AOC_Helpers.TextAfter(testString,'-'), Is.EqualTo("123"));
        Assert.That(AOC_Helpers.TextAfter(testString,'x'), Is.EqualTo(testString));
    }
}
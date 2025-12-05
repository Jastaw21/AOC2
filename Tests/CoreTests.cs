using Shared;

namespace Tests;

public class CoreTests
{
    [Test]
    public void CommaSeperated()
    {
        FileReader reader = new FileReader("CommaSeperatedTest", true);
        List<string> desiredList = ["a", "bg", "c", "d"];

        var data = reader.GetCommaSeperatedInput();

        Assert.That(reader.GetCommaSeperatedInput(), Is.EqualTo(desiredList));
    }
}
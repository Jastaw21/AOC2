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

    [Test]
    public void GetCharacter()
    {
        FileReader reader = new FileReader("MatrixInputTest", true);
        
        
        // out of bounds
        Assert.That(reader.GetCharacterByRowCol(10,1), Is.Null);
        Assert.That(reader.GetCharacterByRowCol(1,10), Is.Null);
        Assert.That(reader.GetCharacterByRowCol(10,10), Is.Null);
        Assert.That(reader.GetCharacterByRowCol(-1,10), Is.Null);
        Assert.That(reader.GetCharacterByRowCol(10,-1), Is.Null);
        Assert.That(reader.GetCharacterByRowCol(-10,-10), Is.Null);
        
        // in bounds
        Assert.That(reader.GetCharacterByRowCol(0,0), Is.EqualTo('.'));
        Assert.That(reader.GetCharacterByRowCol(0,3), Is.EqualTo('@'));
    }
    
}
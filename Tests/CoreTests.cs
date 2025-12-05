using Shared;

namespace Tests;

public class CoreTests
{
    [Test]
    public void CommaSeperated()
    {
        var reader = new FileReader("CommaSeperatedTest", true);
        List<string> desiredList = ["a", "bg", "c", "d"];

        var data = reader.GetCommaSeperatedInput();

        Assert.That(reader.GetCommaSeperatedInput(), Is.EqualTo(desiredList));
    }

    [Test]
    public void GetCharacter()
    {
        var reader = new FileReader("MatrixInputTest", true);
        
        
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

    [Test]
    public void SetCharacter()
    {
        var reader = new FileReader("MatrixInputTest", true);
        
        reader.SetCharacterByRowCol(0,0,'V');
        Assert.That(reader.GetCharacterByRowCol(0,0), Is.EqualTo('V'));
    }

    [Test]
    public void LinesBeforeAndAfter()
    {
        var reader = new FileReader("SeperatedSections", true);

        var before = reader.GetLinesBefore(SeperatorType.BlankRow);
        var after = reader.GetLinesAfter(SeperatorType.BlankRow);

        List<string> desiredBeforeList = ["123", "123", "123"];
        Assert.That(before,Is.EqualTo(desiredBeforeList));
        
        List<string> desiredAfterList = ["lol", "lol", "lol"];
        Assert.That(after,Is.EqualTo(desiredAfterList));
        
    }
}
using Shared;

namespace _2025.Solutions;

public class Day5() : Solution(5)
{
    private Dictionary<string, string> ingredientStatus = [];

    protected override IAnswer Part1()
    {
        var firstPart = Data.GetLinesBefore(SeperatorType.BlankRow);
        var secondPart = Data.GetLinesAfter(SeperatorType.BlankRow);

        var freshIngredients = 0;
        foreach (var range in firstPart)
        {
            var lowerBound = AOC_Helpers.TextBefore(range, '-');
            var upperBound = AOC_Helpers.TextAfter(range, '-');

            for (long ingredient = long.Parse(lowerBound); ingredient <= long.Parse(upperBound); ingredient++)
            {
                ingredientStatus[ingredient.ToString()] = "Fresh";
            }
        }
        
        Console.WriteLine("Starting Second");
        foreach (var ingredient in secondPart)
        {
            if (!ingredientStatus.ContainsKey(ingredient))
                continue;
            else
            {
                freshIngredients++;
            }
        }

        return new Answer<int>(freshIngredients, 1);
    }


    protected override IAnswer Part2()
    {
        return new Answer<int>(0, 2);
    }
}
using System.Net.Mime;

namespace Shared;

public static class AOC_Helpers
{
    public static int WraparoundSum(int startValue, int valueToAdd, int min, int max)
    {
        var range = max - min + 1;
        var raw = startValue + valueToAdd;

        var wrapped = ((raw - min) % range + range) % range + min;
        return wrapped;
    }

    public static int WrapCount(int startValue, int valueToAdd, int min, int max)
    {
        var range = max - min + 1;
        var raw = startValue + valueToAdd;
        if (raw >= 0)
            return (startValue + (valueToAdd)) / range;

        var flippedStart = max - startValue;
        var fullWrapTimes = (flippedStart + Math.Abs(valueToAdd)) / range;
        return fullWrapTimes;
    }


    /// <summary>
    /// Returns text before the specified seperator. If the seperator is not found, returns the text unfettered.
    /// </summary>
    /// <param name="text">The text to be split</param>
    /// <param name="sep">The character on which to split</param>
    /// <returns>All characters before the first instance of the seperator</returns>
    public static string TextBefore(string text, char sep)
    {
        var builtString = "";
        foreach (var character in text)
        {
            if (character == sep)
                return builtString;

            builtString += character;
        }

        return "";
    }

    /// <summary>
    /// Returns text after the specified seperator. If the seperator is not found, returns the text unfettered.
    /// </summary>
    /// <param name="text">The text to be split</param>
    /// <param name="sep">The character on which to split</param>
    /// <returns>All characters after the first instance of the seperator</returns>
    public static string TextAfter(string text, char sep)
    {
        var builtString = "";
        bool seperatorFound = false;
        foreach (var character in text)
        {
            if (character == sep)
            {
                seperatorFound = true;
                continue;
            }

            if (seperatorFound)
                builtString += character;
        }

        if (!seperatorFound)
            return text;

        return builtString;
    }
}
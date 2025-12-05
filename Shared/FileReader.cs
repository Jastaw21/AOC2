using System.Globalization;

namespace Shared;

using System.IO;

public enum SeperatorType
{
    BlankRow,
    Special
}

public class FileReader
{
    public FileReader(string fileName, bool test = false)
    {
        if (!test)
            Read("Inputs/" + fileName);

        else
            Read(fileName);
    }

    public List<string> RawData { get; } = new List<string>();

    public List<string> GetDataNoBlankRows()
    {
        return RawData.FindAll(t => t != "");
    }

    public List<string> GetDataJoinedBlankRowSep()
    {
        List<string> joinedBlankRowSep = [];

        var joinedLine = "";
        var isFirstLine = true;
        foreach (var line in RawData)
        {
            // we've encountered a blank row, add what we've built so far
            if (line == "")
            {
                joinedBlankRowSep.Add(joinedLine);
                joinedLine = ""; // reset the line
                isFirstLine = true;
                continue;
            }

            // add the new line with a space to our list of lines
            if (!isFirstLine)
            {
                joinedLine += " ";
            }

            joinedLine += line;
            isFirstLine = false;
        }

        joinedBlankRowSep.Add(joinedLine); // need to add the last line to it
        return joinedBlankRowSep;
    }

    public List<long> GetLinesAsLong()
    {
        return RawData.Select(long.Parse).ToList();
    }

    public List<int> GetLinesAsInt()
    {
        return RawData.Select(int.Parse).ToList();
    }

    public List<string> GetCommaSeperatedInput()
    {
        var returnList = new List<string>();
        foreach (var line in RawData)
        {
            var builtString = "";

            foreach (var character in line)
            {
                if (character == ',')
                {
                    returnList.Add(builtString);
                    builtString = "";
                }

                else
                {
                    builtString += character;
                }
            }

            returnList.Add(builtString);
        }

        return returnList;
    }

    public char? GetCharacterByRowCol(int row, int col)
    {
        if (row < 0 || row >= RawData.Count)
            return null;
        if (col < 0 || col >= RawData[row].Length)
            return null;

        return RawData[row][col];
    }

    public void SetCharacterByRowCol(int row, int col, char valueToSet)
    {
        if (row < 0 || row >= RawData.Count)
            return;
        if (col < 0 || col >= RawData[row].Length)
            return;

        // strings are immutable, so have to do this silly dance
        var originalStringAsArray = RawData[row].ToCharArray();
        originalStringAsArray[col] = valueToSet;

        // overwrite the whole row
        RawData[row] = new string(originalStringAsArray);
    }

    public List<string> GetLinesBefore(SeperatorType seperatorLine)
    {
        List<string> linesBefore = [];

        foreach (var line in RawData)
        {
            if (line == "" && seperatorLine == SeperatorType.BlankRow)
            {
                return linesBefore;
            }

            linesBefore.Add(line);
        }

        return new List<string>();
    }

    public List<string> GetLinesAfter(SeperatorType seperatorLine)
    {
        List<string> linesAfter = [];
        var hasReachedSep = false;
        foreach (var line in RawData)
        {
            if (line == "" && seperatorLine == SeperatorType.BlankRow)
            {
                hasReachedSep = true;
                continue;
            }

            if (hasReachedSep)
                linesAfter.Add(line);
        }

        return linesAfter;
    }

    public int Lines() => RawData.Count;
    public int Columns() => RawData[0].Length;

    private void Read(string path)
    {
        var exePath = AppDomain.CurrentDomain.BaseDirectory;
        var filePath = Path.Combine(exePath, path + ".txt");

        using (var sr = new StreamReader(filePath))
        {
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                RawData.Add(line);
            }
        }
    }
}
using Shared;

namespace _2025.Solutions;

public readonly struct Direction
{
    public int X { get; }
    public int Y { get; }

    private Direction(int x, int y) => (X, Y) = (x, y);

    public static readonly Direction North = new(0, -1);
    public static readonly Direction NorthEast = new(1, -1);
    public static readonly Direction East = new(1, 0);
    public static readonly Direction SouthEast = new(1, 1);
    public static readonly Direction South = new(0, 1);
    public static readonly Direction SouthWest = new(-1, 1);
    public static readonly Direction West = new(-1, 0);
    public static readonly Direction NorthWest = new(-1, -1);
}

public class Day4() : Solution(4)
{
    protected override IAnswer Part1()
    {
        var accesiblePapers = 0;
        for (var row = 0; row < Data.Lines(); row++)
        for (var col = 0; col < Data.Columns(); col++)
        {
            var isPaper = Data.GetCharacterByRowCol(row, col) == '@';
            if (!isPaper)
                continue;

            var neighbouringPapers = CountNeighbouringPapers(row, col);
            accesiblePapers += neighbouringPapers < 4 ? 1 : 0;
        }

        return new Answer<int>(accesiblePapers, 1);
    }

    private int CountNeighbouringPapers(int row, int col)
    {
        List<Direction> dirs =
        [
            Direction.North, Direction.NorthEast, Direction.East, Direction.SouthEast, Direction.South,
            Direction.SouthWest, Direction.West, Direction.NorthWest
        ];
        var neighbouringPapers = 0;
        foreach (var direction in dirs)
        {
            var neighouringRow = row + direction.X;
            var neighouringCol = col + direction.Y;

            var value = Data.GetCharacterByRowCol(neighouringRow, neighouringCol);

            if (!value.HasValue)
                continue;

            if (value.Value == '@')
                neighbouringPapers++;
        }

        return neighbouringPapers;
    }


    protected override IAnswer Part2()
    {
        return new Answer<int>(0, 2);
    }
}
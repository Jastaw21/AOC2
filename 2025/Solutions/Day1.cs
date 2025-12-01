using Shared;

namespace _2025.Solutions;

public class Day1() : Solution(1)
{
    protected override IAnswer Part1()
    {
        int _currentAngle = 50;
        var zeroHits = 0;
        foreach (var instruction in Data.RawData)
        {
            var directionCode = instruction[0];
            var number = int.Parse(instruction[1..]);

            var valueToAdd = directionCode == 'R' ? number : -number;
            _currentAngle = AOC_Helpers.WraparoundSum(_currentAngle, valueToAdd, 0, 99);

            if (_currentAngle == 0)
                zeroHits++;
        }

        return new Answer<int>(zeroHits, 1);
    }

    protected override IAnswer Part2()
    {
        var angle = 50;
        int _currentAngle = 50;
        var zeroHits = 0;

        foreach (var instruction in Data.RawData)
        {
            var directionCode = instruction[0];
            var number = int.Parse(instruction[1..]);

            if (number > 100)
                zeroHits += number / 100;


            if (directionCode == 'R')
                _currentAngle += number % 100;
            else
                _currentAngle -= number % 100;

            if (_currentAngle >= 100 || (_currentAngle <= 0 && angle > 0))
                zeroHits++;

            if (_currentAngle >= 100)
            {
                _currentAngle %= 100;
            }
            else if (_currentAngle < 0)
            {
                while (_currentAngle < 0)
                {
                    _currentAngle += 100;
                }
            }


            angle = _currentAngle;
        }

        Console.WriteLine($"{zeroHits}");
        return new Answer<int>(zeroHits, 2);
    }
}
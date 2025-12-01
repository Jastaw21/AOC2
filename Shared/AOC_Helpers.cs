namespace Shared;

public static class AOC_Helpers
{

    public static int WraparoundSum(int startValue, int valueToAdd, int min, int max)
    {
        var range  = max - min + 1;
        var raw = startValue + valueToAdd;

        int wrapped = ((raw - min) % range + range) % range + min;
        return wrapped;
    }

    public static int WrapCount(int startValue, int valueToAdd, int min, int max)
    {
        var range  = max - min + 1;
        var raw = startValue + valueToAdd;
        if (raw >= 0)
            return (startValue + (valueToAdd)) / range;

        var flippedStart = max - startValue;
        int fullWrapTimes = (flippedStart + Math.Abs(valueToAdd)) / range;
        return fullWrapTimes;
    }
    
}
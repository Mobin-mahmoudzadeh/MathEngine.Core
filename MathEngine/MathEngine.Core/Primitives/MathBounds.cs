namespace MathEngine.Core.Primitives;

public static class MathBounds
{
    public static double Min(double x, double y)
    {
        if (x < y)
        {
            return x;
        }
        else
        {
            return y;
        }
    }

    public static double Max(double x, double y)
    {
        if (x > y)
        {
            return x;
        }
        else
        {
            return y;
        }
    }

    public static double Clamp(double value, double min, double max)
        {
            if (min > max)
            {
                throw new ArgumentException("min cannot be greater than max.");
            }
            else if (value < min)
            {
                return min;
            }
            else if (value > max)
            {
                return max;
            }
            else
            {
                return value;
            }
        }
}
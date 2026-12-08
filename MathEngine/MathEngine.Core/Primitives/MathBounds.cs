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
}
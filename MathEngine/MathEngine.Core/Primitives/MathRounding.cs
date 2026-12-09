namespace MathEngine.Core.Primitives;

public  static class MathRounding
{
    public static double Floor(double value)
    {
        long wholePart = (long)value;
        
        if (value < wholePart)
        {
            return wholePart - 1;
        }
        else
        {
            return wholePart;
        }
    }
}
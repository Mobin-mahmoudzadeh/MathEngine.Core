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

    public static double Ceiling(double value)
    {
        long wholepart = (long)value;
        
        if(value > wholepart)
        {
            return wholepart + 1;
        }
        else
        {
            return wholepart;
        }
    }
    
    public static double Truncate(double value)
    {
        long wholePart = (long)value;
        return wholePart;
    }
}
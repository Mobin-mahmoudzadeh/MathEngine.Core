namespace MathEngine.Core.Primitives;

/// <summary>
/// Includes functions related to absolute values and determining the sign of numbers.
/// </summary>
public static class MathAbs
{
    /// <summary>
    /// Calculating the absolute value of a number (converting a negative value to a positive one).
    /// </summary>
    public static double Abs(double value) => value < 0 ? -value : value;
    
    /// <summary>
    /// Determine the sign of a number (returns 1 for positive, -1 for negative, and 0 for zero).
    /// </summary>
    public static int Sign(double value) => value < 0 ? -1 : (value > 0 ? 1 : 0);
}
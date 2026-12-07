namespace MathEngine.Core.Primitives;
/// <summary>
/// Includes fundamental mathematical constants, computational precision (epsilon), and angle conversion factors.
/// </summary>
public static class MathConstants
{
    /// <summary>
    /// The number pi (π) with the highest standard decimal precision for the `double` data type.
    /// </summary>
    public const double Pi = 3.1415926535897932;
    
    /// <summary>
    /// Napier's constant, or the base of the natural logarithm (Euler's Number – e).
    /// </summary>
    public const double E = 2.7182818284590451;
    
    /// <summary>
    /// Allowable error, or epsilon, for the precise comparison of floating-point numbers.
    /// </summary>
    public const double Epsilon = 1e-12;
    
    /// <summary>
    /// Conversion factor for angles from degrees to radians.
    /// </summary>
    public const double DegToRad = Pi / 180.0;
    
    /// <summary>
    /// Conversion factor for angles from radians to degrees.
    /// </summary>
    public const double RadToDeg = 180.0 / Pi;
}
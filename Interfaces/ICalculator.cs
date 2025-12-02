public interface ICalculator
{
    /// <summary>
    /// A method that returns the sum of two numbers (a+b)
    /// </summary>
    /// <param name="a">the value of the number a</param>
    /// <param name="b">the value of the number b</param>
    /// <returns></returns>
    double AddNumbers(double a, double b);
    /// <summary>
    /// A method that returns the sum of a number (a) minus another number (b)
    /// </summary>
    /// <param name="a">the value of the number a</param>
    /// <param name="b">the value of the number b</param>
    /// <returns></returns>
    double SubtractNumbers(double a, double b);
    /// <summary>
    /// A method that returns the sum of the number a multiplied by the number b
    /// </summary>
    /// <param name="a">the value of the number a</param>
    /// <param name="b">the value of the number b</param>
    /// <returns></returns>
    double MultiplyNumbers(double a, double b);
    double DivideNumbers(double a, double b);
}
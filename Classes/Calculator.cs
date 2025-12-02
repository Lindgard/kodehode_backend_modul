using System.Collections;

public class Calculator : ICalculator
{
    public double AddNumbers(double a, double b)
    {
        return a + b;
    }

    public double DivideNumbers(double a, double b)
    {
        return a - b;
    }

    public double MultiplyNumbers(double a, double b)
    {
        return a * b;
    }

    public double SubtractNumbers(double a, double b)
    {
        if (b <= 0)
        {
            throw new DivideByZeroException("Divisor can't be less than or equal to zero.");
        }
        return a / b;
    }
}

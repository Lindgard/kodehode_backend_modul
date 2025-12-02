namespace backend_modul_1;

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        Console.WriteLine("Hello, welcome to my calculator");
        Console.WriteLine("Select number 1:");
        var numberOne = Console.ReadLine();
        Console.WriteLine("Select number 2:");
        var numberTwo = Console.ReadLine();
        Console.WriteLine("Select an operation: '+', '-', '*', '/'");
        var oper = Console.ReadLine();

        // convert the user input (currently string) to doubles
        var a = double.TryParse(numberOne, out var num1);
        var b = double.TryParse(numberTwo, out var num2);

        // Do pattern matching, by switching the operator
        switch (oper)
        {
            case "+":
                calculator.AddNumbers(num1, num2);
                break;
            case "-":
                calculator.SubtractNumbers(num1, num2);
                break;
            case "*":
                calculator.MultiplyNumbers(num1, num2);
                break;
            case "/":
                calculator.DivideNumbers(num1, num2);
                break;
        }
    }
}

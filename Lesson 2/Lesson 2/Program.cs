// Dört İşlem Uygulaması

double result = 0;
bool isValid = true;

Console.Write("Enter first number:");
if (!double.TryParse(Console.ReadLine(), out double number1))
{
    Console.WriteLine("Invalid input for first number.");
    return;
}

Console.Write("Enter second number:");
if (!double.TryParse(Console.ReadLine(), out double number2))
{
    Console.WriteLine("Invalid input for second number.");
    return;
}

Console.Write("Choose an operator (+,-,*,/):");
string input = Console.ReadLine();

if (string.IsNullOrEmpty(input) || input.Length != 1)
{
    Console.WriteLine("Invalid operator.");
    return;
}
else
{
    char opr = input[0];
    if (opr == '+')
    {
        result = number1 + number2;
    }
    else if (opr == '-')
    {
        result = number1 - number2;
    }
    else if (opr == '*')
    {
        result = number1 * number2;
    }
    else if (opr == '/')
    {
        if (number2 != 0)
        {
            result = number1 / number2;
        }
        else
        {
            Console.WriteLine("Division by zero is not allowed!");
            isValid = false;
        }
    }
    else
    {
        Console.WriteLine("Invalid operator selected!");
        isValid = false;
    }
    if (isValid)
    {
        Console.WriteLine("Result:" + result);
    }
}













    



// Üç sayının en büyüğü ile en küçüğünü bulan program

double number1, number2, number3;

Console.Write("Enter first number:");
if(!double.TryParse(Console.ReadLine(), out number1))
{
    Console.WriteLine("Invalid input for first number.");
    return;
}

Console.Write("Enter second number:");
if(!double.TryParse(Console.ReadLine(), out number2))
{
    Console.WriteLine("Invalid input for second number.");
    return;
}

Console.Write("Enter third number:");
if (!double.TryParse(Console.ReadLine(), out number3))
{ 
    Console.WriteLine("Invalid input for third number.");
    return;
}

double max = number1;
double min = number1;

if (number2 > max)
{
    max = number2;
}
if (number3 > max)
{
    max = number3;
}
if (number2 < min)
{
    min = number2;
}
if (number3 < min)
{
    min = number3;
}

Console.WriteLine("Biggest number:" + max);
Console.WriteLine("Smallest number:" + min);



using System;

namespace Condition
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.Write("Enter first number: ");
      string numberInput01 = Console.ReadLine()!;
      double number01 = Convert.ToDouble(numberInput01);

      Console.WriteLine();

      Console.Write("Enter second number: ");
      string numberInput02 = Console.ReadLine()!;
      double number02 = Convert.ToDouble(numberInput02);

      string messageToUser = @"Which Operation do you want to perforrm
      1. Summation
      2. Subtraction
      3. Multiplication
      4. Division";

      Console.WriteLine(messageToUser);

      Console.Write("Enter your choice: ");
      string userChoice = Console.ReadLine()!;

      if (userChoice == "1")
      {
        double summation = number01 + number02;
        Console.WriteLine($"The summation is {summation}");
      }
      else if (userChoice == "2")
      {
        double subtraction = number01 - number02;
        Console.WriteLine($"The subtraction is {subtraction}");
      }
      else if (userChoice == "3")
      {
        double multiplication = number01 * number02;
        Console.WriteLine($"The multiplication is {multiplication}");
      }
      else if (userChoice == "4")
      {
        double division = number01 / number02;
        if (number02 == 0)
        {
          Console.WriteLine("Math Error!!!");
        }
        else
        {
          Console.WriteLine($"The division is {division}");
        }
      }
    }
  }
}
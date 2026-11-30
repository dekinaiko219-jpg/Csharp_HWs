using System;
using System.Collections.Generic;
public class Program
{
    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }
        return result;
    }
    static void Main()
    {
        List<int> numbers = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        };
        List<int> evenNumbers = Filter(numbers, number => number % 2 == 0);
        List<int> greaterThanFive = Filter(numbers, number => number > 5);
        Console.WriteLine("Чётные числа:");
        foreach (int number in evenNumbers)
        {
            Console.Write(number + " ");
        }
        Console.WriteLine();
        Console.WriteLine("Числа больше 5:");
        foreach (int number in greaterThanFive)
        {
            Console.Write(number + " ");
        }
    }
}
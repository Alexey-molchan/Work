using System;

class Program
{
    public static void TestPascalTriangle()
    {
        int n = 5;
        string result = "";
        
        for (int line = 0; line < n; line++)
        {
            int value = 1;
            for (int i = 0; i <= line; i++)
            {
                result += value + " ";
                value = value * (line - i) / (i + 1);
            }
            result += "|";
        }
        
        bool testPassed = result.Contains("1 4 6 4 1") && result.Contains("1 3 3 1");
        Console.WriteLine(testPassed ? "✓ Тест пройден" : "✗ Тест не пройден");
    }

    static void Main()
    {
        TestPascalTriangle();
        Console.WriteLine();
        
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        
        for (int line = 0; line < n; line++)
        {
            Console.Write(new string(' ', (n - line - 1) * 2));
            
            int value = 1;
            for (int i = 0; i <= line; i++)
            {
                Console.Write(value + " ");
                value = value * (line - i) / (i + 1);
            }
            Console.WriteLine();
        }
        
        Console.ReadLine();
    }
}
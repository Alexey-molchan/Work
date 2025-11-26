using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine()!);
        
        for (int line = 0; line < n; line++)
        {
            Console.Write(new string(' ', (n - line - 1) * 3));
            
            int value = 1;
            for (int i = 0; i <= line; i++)
            {
                Console.Write($"{value,-6}");
                value = value * (line - i) / (i + 1);
            }
            Console.WriteLine();
        }
    }
}

using System;

class Program
{
    static void Main()
    {
        // 1) Приветствие
        Console.Write("Введите ваше имя: ");
        string name = Console.ReadLine();
        Console.WriteLine($"Привет, {name}!");

        // 2) Сортировка массива по возрастанию
        Console.Write("Введите числа через пробел: ");
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(parts, int.Parse);
        Array.Sort(arr);
        Console.WriteLine("Отсортированный массив: " + string.Join(" ", arr));

        // 3) НОД двух чисел
        Console.Write("Введите два целых числа через пробел: ");
        string[] ab = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(ab[0]);
        int b = int.Parse(ab[1]);
        Console.WriteLine($"НОД({a}, {b}) = {Gcd(a, b)}");
    }

    static int Gcd(int x, int y)
    {
        x = Math.Abs(x);
        y = Math.Abs(y);
        while (y != 0)
        {
            int t = x % y;
            x = y;
            y = t;
        }
        return x;
    }
}

using System;

class Program
{
    static double F(double x)
    {
        return 1.0 / Math.Sqrt(0.7 + 1.2 * x * x);
    }

    static void Main()
    {
        double a = 0.6;
        double b = 1.8;
        int n = 100;
        double h = (b - a) / n;

        double left = 0;
        double right = 0;
        double middle = 0;
        double sum = 0;
        double odd = 0;
        double even = 0;

        // Метод левых прямоугольников
        for (int i = 0; i < n; i++)
        {
            left += F(a + i * h);
        }

        left *= h;

        // Метод правых прямоугольников
        for (int i = 1; i <= n; i++)
        {
            right += F(a + i * h);
        }

        right *= h;

        // Метод средних прямоугольников
        for (int i = 0; i < n; i++)
        {
            middle += F(a + (i + 0.5) * h);
        }

        middle *= h;

        // Метод трапеций
        sum = (F(a) + F(b)) / 2;

        for (int i = 1; i < n; i++)
        {
            sum += F(a + i * h);
        }

        double trapezoid = h * sum;

        // Метод парабол (Симпсона)
        for (int i = 1; i < n; i += 2)
        {
            odd += F(a + i * h);
        }

        for (int i = 2; i < n; i += 2)
        {
            even += F(a + i * h);
        }

        double simpson = h / 3 *
            (F(a) + F(b) + 4 * odd + 2 * even);


        Console.WriteLine("Вариант 13");
        Console.WriteLine("Интеграл: от 0.6 до 1.8");
        Console.WriteLine("Количество разбиений: " + n);
        Console.WriteLine();

        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("| Метод                  | Значение         |");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("| Левые прямоугольники   | " + left.ToString("F8") + "       |");
        Console.WriteLine("| Правые прямоугольники  | " + right.ToString("F8") + "       |");
        Console.WriteLine("| Средние прямоугольники | " + middle.ToString("F8") + "       |");
        Console.WriteLine("| Трапеции               | " + trapezoid.ToString("F8") + "       |");
        Console.WriteLine("| Симпсона               | " + simpson.ToString("F8") + "       |");
        Console.WriteLine("---------------------------------------------");

        Console.ReadKey();
    }
}

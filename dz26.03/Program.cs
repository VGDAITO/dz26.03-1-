using System.Globalization;

namespace dz26._03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 1
            int a, b, c;

            Console.WriteLine("Введите длину прямоугольника A: ");
            a = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите ширину прямоугольника B: ");
            b = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите сторону квадрата C: ");
            c = int.Parse(Console.ReadLine());

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Ошибка числа должны быть положительными!");
                return;
            }


            int countA = a / c;
            int countB = b / c;

            int count = countA * countB;

            if (count == 0)
            {
                Console.WriteLine("На данном прямоугольнике нельзя разместить квадрат со стороны C");
                Console.WriteLine("Незанятая площадь: " + (a * b));
            }
            else
            {
                int useArea = count * c * c;
                int availablArea = a * b - useArea;

                Console.WriteLine("Кол-вро квадратов: " + count);
                Console.WriteLine("Незанятая часть: " + availablArea);
            }



            // Задача 2

            double S = 10000;

            double P;
            int K = 0;

            Console.WriteLine("Введите значение P: ");
            P = int.Parse(Console.ReadLine());

            if (P <= 0 || P >= 25)
            {
                Console.WriteLine("Ошибка Р должно быть больше 0 и меньше 25");
                return;
            }

            while (S <= 11000)
            {
                S = S + S * P / 100;
                K++;
            }
            Console.WriteLine("Кол-во месяцев: " + K);
            Console.WriteLine("Итоговый размер вклада: " + S);

            // Задача 3

            int z = 3;
            int x = 7;


            if (z <= 0 || x <= 0 || z >= x)
            {
                Console.WriteLine("Ошибка! A и B должны быть положительными, и A должно быть меньше B.");
                return;
            }

            for (int i = z; i <= x; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }

            // Задача 4

            int N = 123;
            int num = 0;

            while (N > 0)
            {
                int digit = N % 10;
                num = num * 10 + digit;
                N = N / 10;
            }
           Console.WriteLine("Число в обратном порядке: " + num);
        }
    }
}

using System;

namespace Lab_1
{
    class Program
    {
        static void Main(string[] args)
        {
            // вывод вида уровнения
            Console.WriteLine("Решение уравнения вида A*x^2 + B*x + C = 0");

            int A, B, C;

            // ввод коэфф с обработкой исключений
            try
            {
                Console.Write("Введите коэффициент A: ");
                A = int.Parse(Console.ReadLine());

                Console.Write("Введите коэффициент B: ");
                B = int.Parse(Console.ReadLine());

                Console.Write("Введите коэффициент C: ");
                C = int.Parse(Console.ReadLine());
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка ввода: введены некорректные данные (не числа). Программа завершена.");
                return;
            }

            // проверка значений на соответствие ограничениям (коэфф <= 10000)
            if (Math.Abs(A) > 10000 || Math.Abs(B) > 10000 || Math.Abs(C) > 10000)
            {
                Console.WriteLine("Ошибка ввода: значение коэффициента выходит за допустимый диапазон (по модулю <= 10000). Программа завершена.");
                return;
            }

            // проверка уравнения (линейное или квадратное)
            if (A == 0)
            {
                // линейное уравнение B*x + C = 0
                Console.WriteLine("\nУравнение является линейным: {0}*x + {1} = 0", B, C);

                if (B != 0)
                {
                    // 1 корень: x = -C / B
                    double x = (double)-C / B; // приведение к вещественному числу (дабл) 
                    Console.WriteLine("Корень уравнения: x = {0:F3}", x);
                }
                else if (C == 0)
                {
                    Console.WriteLine("Корнем уравнения является любое действительное число.");
                }
                else
                {
                    Console.WriteLine("Уравнение не имеет корней.");
                }
            }
            else
            {
                // квадратное уравнение A*x^2 + B*x + C = 0
                Console.WriteLine("\nУравнение является квадратным: {0}*x^2 + {1}*x + {2} = 0", A, B, C);

                // вычисление дискриминанта
                double D = (double)B * B - 4.0 * A * C;
                Console.WriteLine("Дискриминант D = {0:F3}", D);

                if (D > 0)
                {
                    double x1 = (-B + Math.Sqrt(D)) / (2.0 * A);
                    double x2 = (-B - Math.Sqrt(D)) / (2.0 * A);
                    Console.WriteLine("Уравнение имеет два действительных корня:");
                    Console.WriteLine("x1 = {0:F3}", x1);
                    Console.WriteLine("x2 = {0:F3}", x2);
                }
                else if (D == 0)
                {
                    double x = -B / (2.0 * A);
                    Console.WriteLine("Уравнение имеет один действительный корень (кратности 2):");
                    Console.WriteLine("x = {0:F3}", x);
                }
                else
                {
                    Console.WriteLine("Действительных корней уравнения не существует.");
                }
            }

            // задержка закрытия консоли (опционально)
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
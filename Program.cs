using System;

class Program
{
    // Функція перевірки високосного року
    static bool IsLeapYear(int year)
    {
        // Умова високосного року:    Рік ділиться на 4, але не ділиться на 100     або рік ділиться на 400
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }

    static void Main()
    {
        // Встановлюємо кодування для коректного відображення українських літер
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int year;

        do
        {
            Console.Write("Введіть рік (Для виходу з програми натисніть 0): ");
            year = Convert.ToInt32(Console.ReadLine());

            if (year != 0)
            {
                if (IsLeapYear(year))
                {
                    Console.WriteLine($"{year} рік є високосним.");
                }
                else
                {
                    Console.WriteLine($"{year} рік не є високосним.");
                }
            }

        } while (year != 0); // цикл працює поки не введено 0

        Console.WriteLine("Програму завершено.");
    }
}

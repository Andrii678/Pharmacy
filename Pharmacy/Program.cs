using System;
using System.Globalization;
using System.Text;

namespace Pharmacy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Аптека ===");
                Console.WriteLine("1 — довідка про тему та сутність");
                Console.WriteLine("2 — табулювання вартості за кількістю/обсягом");
                Console.WriteLine("3 — таблиця продажів/видач");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowHelp();
                        Pause();
                        break;

                    case "2":
                        ShowPriceTabulation();
                        Pause();
                        break;

                    case "3":
                        ShowSalesTable();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню. Введіть номер зі списку.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowHelp()
        {
            Console.WriteLine("=== Довідка: Варіант 10 — Аптека ===");
            Console.WriteLine("Головна сутність: Лікарський засіб");
            Console.WriteLine("Довідник: Форма випуску (код, назва, чи активний)");
            Console.WriteLine("Додаткова сутність наскрізного проєкту: Користувач");
            Console.WriteLine();
            Console.WriteLine("Поля головної сутності «Лікарський засіб»:");
            Console.WriteLine("  1. код                  — int");
            Console.WriteLine("  2. назва                — string");
            Console.WriteLine("  3. виробник             — string");
            Console.WriteLine("  4. код форми випуску    — int");
            Console.WriteLine("  5. кількість            — int");
            Console.WriteLine("  6. ціна                 — double");
            Console.WriteLine("  7. термін придатності    — int");
            Console.WriteLine("  8. чи за рецептом       — bool");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина теми: ліки, у яких термін придатності спливає за 30 днів.");
        }

        static double CalculateBatchCost(int quantity, double unitPrice)
        {
            return quantity * unitPrice;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value))
                {
                    Console.WriteLine("Помилка: введіть коректне ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне дійсне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void ShowPriceTabulation()
        {
            Console.WriteLine("=== Табулювання вартості за кількістю упаковок ===");
            Console.WriteLine("Базова ціна 1 упаковки: 120.00 грн.");
            Console.WriteLine();

            double from = 1.0;
            double to = 8.0;
            double step = 0.5;
            double unitPrice = 120.0;

            Console.WriteLine($"{"Кількість",10} {"Ціна од., грн",16} {"Сума, грн",14}");
            Console.WriteLine("------------------------------------------");

            for (double qty = from; qty <= to + 1e-9; qty += step)
            {
                double total = qty * unitPrice;
                Console.WriteLine($"{qty,10:F2} {unitPrice,16:F2} {total,14:F2}");
            }
        }

        static void ShowSalesTable()
        {
            Console.WriteLine("=== Таблиця продажів/видач===");
            Console.Write("Введіть кількість рядків: ");
            string rowsInput = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(rowsInput, out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість стовпців: ");
            string colsInput = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(colsInput, out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути додатним цілим числом.");
                return;
            }

            Console.WriteLine();

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Рядок",10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"Зміна {col}",10}");
            }
            Console.WriteLine($"{"Разом",10}");

            int lineWidth = 10 * (cols + 2);
            Console.WriteLine(new string('-', lineWidth));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{$"День {row}",10}");

                for (int col = 1; col <= cols; col++)
                {
                    int value = row * 5 + col * 3;
                    rowTotal += value;
                    colTotals[col - 1] += value;
                    Console.Write($"{value,10}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write($"{"Разом",10}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],10}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}
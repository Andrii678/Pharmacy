using System;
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
                        Console.WriteLine("soon..");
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
            Console.WriteLine("Поля головної сутності «Лікарський засіб» (8 полів):");
            Console.WriteLine("  1. код                  — int");
            Console.WriteLine("  2. назва                — string");
            Console.WriteLine("  3. виробник             — string");
            Console.WriteLine("  4. код форми випуску    — int (посилання на довідник)");
            Console.WriteLine("  5. кількість            — int");
            Console.WriteLine("  6. ціна                 — double");
            Console.WriteLine("  7. термін придатності    — int");
            Console.WriteLine("  8. чи за рецептом       — bool");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина теми: ліки, у яких термін придатності спливає за 30 днів.");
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
    }
}
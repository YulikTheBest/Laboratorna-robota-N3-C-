using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab3
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("uk-UA");
            CultureInfo.CurrentUICulture = new CultureInfo("uk-UA");

            string choice;
            do
            {
                Console.Clear();
                Console.WriteLine("===== МЕНЮ ЛР3 =====");
                Console.WriteLine("1 – Завдання 1 (рядки)");
                Console.WriteLine("2 – Завдання 2 (файли)");
                Console.WriteLine("3 – Завдання 3 (файлова версія 1(b))");
                Console.WriteLine("0 – Вихід");
                Console.Write("Ваш вибір: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;

                    case "2":
                        RunTask2();
                        break;

                    case "3":
                        RunTask3();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Неправильний вибір!");
                        Console.ReadKey();
                        break;
                }

            } while (choice != "0");
        }

        // =============================================
        //             З А В Д А Н Н Я   1
        // =============================================
        static void RunTask1()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 1 (рядки) ===\n");

            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();

            string a = StringTasks.RemoveEverySecondWord(text);
            string b = StringTasks.RemoveWordsSameStartEnd(text);

            Console.WriteLine("\n1(a) Кожне друге слово видалено:");
            Console.WriteLine(a);

            Console.WriteLine("\n1(b) Видалені слова, що починаються і закінчуються однією літерою:");
            Console.WriteLine(b);

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }

        // =============================================
        //             З А В Д А Н Н Я   2
        // =============================================
        static void RunTask2()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 2 (файли) ===\n");

            Console.Write("Введіть шлях файлу для читання: ");
            string filename = Console.ReadLine();

            if (!File.Exists(filename))
            {
                Console.WriteLine("Файл не існує!");
                Console.ReadKey();
                return;
            }

            string text;

            using (StreamReader sr = new StreamReader(filename))
                text = sr.ReadToEnd();

            Console.WriteLine("\n--- Вміст файлу ---");
            Console.WriteLine(text);

            Console.WriteLine("\nОберіть дію:");
            Console.WriteLine("1 – Видалити кожне друге слово");
            Console.WriteLine("2 – Видалити слова, що починаються і закінчуються однією літерою");
            Console.Write("Ваш вибір: ");
            string ch = Console.ReadLine();

            string result;

            if (ch == "1")
                result = StringTasks.RemoveEverySecondWord(text);
            else if (ch == "2")
                result = StringTasks.RemoveWordsSameStartEnd(text);
            else
            {
                Console.WriteLine("Невірний вибір!");
                Console.ReadKey();
                return;
            }

            Console.Write("\nВведіть ім’я файлу для збереження результату: ");
            string outName = Console.ReadLine();

            using (StreamWriter sw = new StreamWriter(outName))
                sw.Write(result);

            Console.WriteLine("\nРезультат збережено!");
            Console.ReadKey();
        }

        // =============================================
        //             З А В Д А Н Н Я   3
        // =============================================
        static void RunTask3()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 3 (файлова версія пункту 1(b) варіанта 6) ===\n");

            Console.WriteLine("Поточна директорія: " + Directory.GetCurrentDirectory());
            string input = "input.txt";
            string output = "output.txt";

            if (!File.Exists(input))
            {
                Console.WriteLine("Файлу input.txt немає! Створи його поряд з .exe");
                Console.ReadKey();
                return;
            }

            string text = File.ReadAllText(input);

            string result = StringTasks.RemoveWordsWithExact3Vowels(text);

            File.WriteAllText(output, result);

            Console.WriteLine("Обробку виконано! Результат → output.txt");
            Console.ReadKey();
        }
    }


    // ======================================================
    //                  К Л А С   Д Л Я   Р Я Д К І В
    // ======================================================
    public static class StringTasks
    {
        // ---------- Варіант 1(a) ----------
        public static string RemoveEverySecondWord(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            for (int i = 0; i < words.Length; i++)
                if (i % 2 == 0)     // залишаємо тільки непарні за рахунком (0,2,4...)
                    result.Add(words[i]);

            return string.Join(" ", result);
        }

        // ---------- Варіант 1(b) ----------
        public static string RemoveWordsSameStartEnd(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            foreach (string w in words)
            {
                char first = char.ToLower(w[0]);
                char last = char.ToLower(w[w.Length - 1]);

                if (first != last)
                    result.Add(w);
            }

            return string.Join(" ", result);
        }

        // ---------- Варіант 6(b) ----------
        // Знищує слова, що містять рівно 3 голосні
        public static string RemoveWordsWithExact3Vowels(string text)
        {
            string vowels = "аеєиіїоуюяaeiou";

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            foreach (string w in words)
            {
                int count = 0;

                // Підрахунок голосних вручну
                foreach (char c in w.ToLower())
                {
                    if (vowels.Contains(c))
                    {
                        count++;
                    }
                }

                if (count != 3)
                    result.Add(w);
            }

            return string.Join(" ", result);
        }
    }
}


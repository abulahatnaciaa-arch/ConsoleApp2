using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static int CounterWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }
        static int CountSymbilsWithoutSpaces(string text)
        {
            int count = 0;
            foreach (char symbol in text)
            {
                if (symbol == ' ')
                    count++;
            }
            return count;
        }

        static bool IsItQuestion(string text)
        {
            string clearText = text.Trim();
            if (clearText.Length == 0)
                return false;

            return clearText[clearText.Length - 1] == '?';
        }
        static string SearchLongeatWord(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
                   StringSplitOptions.RemoveEmptyEntries);

            string longestWord = "";
            foreach (string word in words)
            {
                if (word.Length > longestWord.Length)
                    longestWord = word;
            }
            return longestWord;
        }


        static int UniqueWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
                    StringSplitOptions.RemoveEmptyEntries);

            List<string> unique = new List<string>();

            foreach (string word in words)
            {
                if (unique.IndexOf(word) == -1)
                    unique.Add(word);
            }

            return unique.Count;
        }




        static string MoodText(string text)
        {
            string[] positive = { "Хорошо", "Отлично", "Прекрасно" };
            string[] negative = { "Плохо", "Ужасно", "говнище" };
            foreach (string word in positive)
            {
                if (text.Contains(word))
                {
                    return "Положительный";
                }

            }
            foreach (string word in negative)
            {
                if (text.Contains(word))
                {
                    return "Негативный";
                }
            }
            return "Нейтральный";

        }
        static void Menu()
        {
            Console.WriteLine("1. Ввести текст для анализа");
            Console.WriteLine("2.Выйти");
            Console.Write("Выберите действие: ");


        }
        static void Results(string text)
        {
            Console.WriteLine("Результаты");
            Console.WriteLine($"Текст: \"{text}\"");
            Console.WriteLine($"Является вопросом: {(IsItQuestion(text) ? "Да" : "Нет")}");
            Console.WriteLine($"Самое длинное слово: {SearchLongeatWord(text)}");
            Console.WriteLine($"Количество уникальных слов: {UniqueWords(text)}");
            Console.WriteLine($"Тон текста: {MoodText(text)}");


        }

        static void Main(string[] args)
        {
            string choice;
            do
            {
                Menu(); choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Введите текст для анализа: ");
                        string text = Console.ReadLine(); Results(text);
                        break;
                    case "2":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Некорректный выбор. Введите 1  или 2.");
                        break;
                }
            }
            while (choice != "2");
        }
    }
}

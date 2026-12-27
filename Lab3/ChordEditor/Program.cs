using System;
using System.Text;
using ChordLibrary;

namespace ChordEditor
{
    internal class Program
    {
        private static readonly Progression progression = new Progression();
        private static readonly CommandHistory history = new CommandHistory();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("РЕДАКТОР ПРОГРЕСІЇ АКОРДІВ");
            Console.WriteLine("add Am F C - додати акорди");
            Console.WriteLine("del 2      - видалити акорд за номером");
            Console.WriteLine("tr 2       - транспонувати на 2 півтони");
            Console.WriteLine("undo, redo - скасувати, повторити дію");
            Console.WriteLine("exit       - вихід");
            Console.WriteLine();

            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? "exit";
                string[] words = line.Split(
                    new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0)
                {
                    continue;
                }
                if (words[0] == "exit")
                {
                    break;
                }

                try
                {
                    Run(words);
                }
                catch (Exception e) when (e is FormatException ||
                    e is ArgumentException ||
                    e is InvalidOperationException)
                {
                    Console.WriteLine("Помилка: " + e.Message);
                }
                Console.WriteLine("Прогресія: " + progression);
            }
        }

        private static void Run(string[] words)
        {
            switch (words[0])
            {
                case "add":
                    for (int i = 1; i < words.Length; i++)
                    {
                        Chord chord = Chord.Parse(words[i]);
                        history.Execute(new AddChordCommand(progression, chord));
                    }
                    break;
                case "del":
                    int index = ReadNumber(words) - 1;
                    history.Execute(new RemoveChordCommand(progression, index));
                    break;
                case "tr":
                    int semitones = ReadNumber(words);
                    history.Execute(new TransposeCommand(progression, semitones));
                    break;
                case "undo":
                    Console.WriteLine("Скасовано: " + history.Undo().Description);
                    break;
                case "redo":
                    Console.WriteLine("Повторено: " + history.Redo().Description);
                    break;
                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }

        private static int ReadNumber(string[] words)
        {
            int number;
            if (words.Length != 2 || !int.TryParse(words[1], out number))
            {
                throw new FormatException(
                    "Після команди потрібне одне ціле число.");
            }
            return number;
        }
    }
}

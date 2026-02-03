namespace BlogConsole.UI
{
    public class ConsoleHelper
    {
        public static void DisplayTitle(string title)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine(title.PadLeft(title.Length + (50 - title.Length) / 2));
            Console.WriteLine(new string('=', 50) + "\n");
        }

        public static void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERREUR] {message}\n");
            Console.ResetColor();
        }

        public static void DisplaySuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCÈS] {message}\n");
            Console.ResetColor();
        }

        public static void DisplayInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n[INFO] {message}\n");
            Console.ResetColor();
        }

        public static void PressAnyKeyToContinue()
        {
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        public static string ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;
                DisplayError("Veuillez entrer un nombre valide.");
            }
        }

        public static void DisplaySeparator()
        {
            Console.WriteLine(new string('-', 50));
        }
    }
}

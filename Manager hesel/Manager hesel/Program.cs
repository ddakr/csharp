using System.Runtime.InteropServices.Marshalling;
using System.Linq;
using manažer_hesel;

namespace manažer_hesel
{
    internal class Program
    {
        private static User user;
        private static List<Card> karty;

        static void Main(string[] args)
        {
            userLogin();
            karty = AccountStorage.LoadCards();
            user = new User();

            while (true)
            {
                drawMenu();
            }
        }

        /// <summary>
        /// Přihlašovací proces, který ověřuje uživatelské jméno a heslo.
        /// </summary>
        private static void userLogin()
        {
            while (true)
            {
                Console.WriteLine("Uživatelske jmeno: ");
                string username = Console.ReadLine();
                Console.WriteLine("Heslo: ");
                string pass = Console.ReadLine();

                Login newlogin = new Login();
                if (!newlogin.Authenticate(username, pass))
                {
                    Console.WriteLine("Přihlášení nebylo úspěšné");
                    Console.WriteLine("Znova");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("Přihlášení bylo úspěšné");
                    Console.WriteLine("Stiskněte libovolnou klavesu pro pokračování");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
            }
        }

        /// <summary>
        /// Vykreslí hlavní menu a zpracuje volbu uživatele.
        /// </summary>
        private static void drawMenu()
        {
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╔════════════════════════════════╗");
            Console.WriteLine(" ║           SPRÁVA ÚČTŮ          ║");
            Console.WriteLine(" ╠════════════════════════════════╣");
            Console.ResetColor();

            VypisPolozku("1", "Přidat účet", ConsoleColor.Green);
            VypisPolozku("2", "Zobrazit účty", ConsoleColor.Yellow);
            VypisPolozku("3", "Smazat účet", ConsoleColor.Red);
            VypisPolozku("4", "Upravit účet", ConsoleColor.Magenta);
            VypisPolozku("5", "Přidat kartu", ConsoleColor.Gray);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╟────────────────────────────────╢");
            Console.ResetColor();

            VypisPolozku("0", "Odhlásit se", ConsoleColor.DarkGray);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╚════════════════════════════════╝");
            Console.ResetColor();

            Console.Write("\n  Vyberte možnost: ");

            switch (Console.ReadKey().Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Console.Clear();
                    user.addAccount();
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Console.Clear();
                    user.showAccounts();
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Console.Clear();
                    user.deleteAccounts();
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Console.Clear();
                    user.editAccounts();
                    break;

                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    Console.Clear();
                    karty.Add(Cards.addCard());
                    AccountStorage.SaveCards(karty);
                break;

                case ConsoleKey.D0:
                case ConsoleKey.NumPad0:
                    Console.Clear();
                    Environment.Exit(0);
                    break;

                default:
                    Console.Clear();
                    break;
            }
        }

        private static void VypisPolozku(string klavesa, string text, ConsoleColor barva)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(" ║ ");
            Console.ForegroundColor = barva;
            Console.Write($"[{klavesa}] ");
            Console.ResetColor();
            Console.Write(text.PadRight(27));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");
            Console.ResetColor();
        }
    }
}
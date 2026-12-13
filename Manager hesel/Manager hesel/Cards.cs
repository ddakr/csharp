using System.Diagnostics;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace manažer_hesel
{
    internal class Cards
    {
        /// <summary>
        /// Vykreslí menu správy karet a zpracuje volbu uživatele.
        /// </summary>
        public static void drawMenuCards(User user)
        {
            while (true)
            {
                Console.Clear();
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ╔════════════════════════════════╗");
                Console.WriteLine(" ║           SPRÁVA KARET         ║");
                Console.WriteLine(" ╠════════════════════════════════╣");
                Console.ResetColor();

                VypisPolozku("1", "Přidat kartu", ConsoleColor.Green);
                VypisPolozku("2", "Zobrazit karty", ConsoleColor.Yellow);
                VypisPolozku("3", "Smazat kartu", ConsoleColor.Cyan);
                VypisPolozku("4", "Upravit kartu", ConsoleColor.Magenta);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ╟────────────────────────────────╢");
                Console.ResetColor();

                VypisPolozku("5", "Zpět do hlavního menu", ConsoleColor.DarkYellow);
                VypisPolozku("0", "Ukončit program", ConsoleColor.DarkGray);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ╚════════════════════════════════╝");
                Console.ResetColor();

                Console.Write("\n  Vyberte možnost: ");
                /// <summary>
                /// Cyklus switch, pomocí kterého vybírame možnosti karet.
                /// </summary>
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        Console.Clear();
                        Cards.addCard();
                        break;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        Console.Clear();
                        Cards.showCards();
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        Console.Clear();
                        Cards.deleteCards();
                        break;
                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        Console.Clear();
                        Cards.editCards();
                        break;
                    case ConsoleKey.D5:
                    case ConsoleKey.NumPad5:
                        return;                 // zpět do hlavního menu
                    case ConsoleKey.D0:
                    case ConsoleKey.NumPad0:
                        Environment.Exit(0);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Metoda vytvořená AI, pro pomoc designu v menu 
        /// </summary>
        private static void VypisPolozku(string klavesa, string text, ConsoleColor barva)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" ║ ");
            Console.ForegroundColor = barva;
            Console.Write($"[{klavesa}] ");
            Console.ResetColor();
            Console.Write(text.PadRight(27));
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        /// <summary>
        /// Pomocná metoda pro vykreslení položky v menu úpravy karty
        /// </summary>
        private static void VypisPolozkuUpravy(string klavesa, string text, ConsoleColor barva)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" ║ ");
            Console.ForegroundColor = barva;
            Console.Write($"[{klavesa}] ");
            Console.ResetColor();
            Console.Write(text.PadRight(34));
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        /// <summary>
        /// Seznam karet a údaje jedné karty
        /// </summary>
        public static List<Cards> seznamKaret = AccountStorage.LoadCards();
        public string CisloKarty { get; set; }
        public string JmenoMajitele { get; set; }
        public string DatumPlat1 { get; set; }
        public string DatumPlat2 { get; set; }
        public string Cvv { get; set; }

        /// <summary>
        /// přidání karty 
        /// </summary>
        public static void addCard()
        {
            /// <summary>
            /// datum splatnosti1 tvori cislo pred lomitkem a datum splatnosti2 tvori cislo za lomitkem
            /// </summary>
            string jmenoMajitele = null;
            string cisloKarty = null;
            string datumPlat1 = null;
            string datumPlat2 = null;
            string cvv = null;

            /// <summary>
            /// kontroly vstupu, všechny fungujou stejně přes cyklus while, který nepustí uživatele dál dokud nezadá potřebný vstup
            /// </summary>
            while (string.IsNullOrWhiteSpace(jmenoMajitele))
            {
                Console.WriteLine("Vypiš jméno držitele karty:");
                jmenoMajitele = Console.ReadLine();
            }
            while (cisloKarty == null)
            {
                Console.WriteLine("Vypište čislo karty (16 místné):");
                string cislo = Console.ReadLine();

                if (cislo.Length == 16 && cislo.All(char.IsDigit))
                {
                    cisloKarty = cislo;
                }
            }
            while (datumPlat1 == null)
            {
                Console.WriteLine("Vypište první 2 číslice před lomítkem:");
                string vstup = Console.ReadLine();

                if (vstup != null && vstup.Length == 2 && vstup.All(char.IsDigit))
                {
                    datumPlat1 = vstup;
                }
            }
            while (datumPlat2 == null)
            {
                Console.WriteLine("Vypište poslední 2 číslice po lomítku:");
                string vstup = Console.ReadLine();

                if (vstup != null && vstup.Length == 2 && vstup.All(char.IsDigit))
                {
                    datumPlat2 = vstup;
                }
            }
            while (cvv == null)
            {
                Console.WriteLine("Vypište cvv číslo");
                string vstup = Console.ReadLine();

                if (vstup != null && vstup.Length == 3 && vstup.All(char.IsDigit))
                {
                    cvv = vstup;
                }
            }
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Úspěšně jste zadali všechny potřebné údaje");
            Console.ResetColor();

            // vytvorí prázdný objekt 
            Cards novaKarta = new Cards();
            // promenne ktere naplní objekt 
            novaKarta.CisloKarty = cisloKarty;
            novaKarta.JmenoMajitele = jmenoMajitele;
            novaKarta.DatumPlat1 = datumPlat1;
            novaKarta.DatumPlat2 = datumPlat2;
            novaKarta.Cvv = cvv;
            // vytvori objekt ktery se pak ulozi do seznamu 
            seznamKaret.Add(novaKarta);
            /// <summary>
            /// uloží karty do souboru 
            /// </summary>
            AccountStorage.SaveCards(seznamKaret);
            Console.ReadKey();
        }

        /// <summary>
        /// zobrazit karty pomocí cyklu for each
        /// </summary>
        public static void showCards()
        {
            foreach (Cards Karta in seznamKaret)
            {
                Console.WriteLine($"Jméno držitele karty:{Karta.JmenoMajitele},Číslo karty:{Karta.CisloKarty},Datum splatnosti:{Karta.DatumPlat1}/{Karta.DatumPlat2},Cvv:{Karta.Cvv}\n");
            }
            Console.ReadKey();
        }

        /// <summary>
        /// Metoda pro vymazání karet
        /// </summary>
        public static void deleteCards()
        {
            /// <summary>
            /// Povolá metodu pro načtení karet 
            /// </summary>
            showCards();
            /// <summary>
            /// Uživatel zadá vstup existujícího jména držitele karty a pomocí vstupu se pak spustí cyklus foreach, který vybere správnou kartu a pokud nenalezl uživatele vypíše chybovou hlášku 
            /// </summary>
            Console.WriteLine("Vypište název držitele u kterého chcete smazat kartu");
            string drzitel = Console.ReadLine();
            Cards nalezena = null;
            foreach (Cards Karta in seznamKaret)
            {
                if (Karta.JmenoMajitele == drzitel)
                {
                    nalezena = Karta;
                }
            }
            if (nalezena != null)
            {
                seznamKaret.Remove(nalezena);
                AccountStorage.SaveCards(seznamKaret);
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Karta byla úspěšně vymazána");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Držitel s tímto názvem nebyl nalezen");
            }
            Console.ResetColor();

            Console.ReadKey();
        }

        /// <summary>
        /// metoda pro editaci karet, začátek funguje stejně jako u delete, ale po zadání uživatele se vykreslí menu a pomocí switch cyklu se vybírají možnsti podle toho co chci upravit, následující proměnny mají logiku vnitřích funkcí které se volají pouze v daných možnostech 
        /// </summary>
        public static void editCards()
        {
            showCards();

            Console.WriteLine("Vypište jméno držitele, kterého chcete upravit:");
            string hledaneJmeno = Console.ReadLine();

            Cards nalezena = null;
            foreach (Cards karta in seznamKaret)
            {
                if (karta.JmenoMajitele == hledaneJmeno)
                {
                    nalezena = karta;
                }
            }

            if (nalezena == null)
            {
                Console.WriteLine("Takový držitel nebyl nalezen.");
                Console.ReadKey();
                return;
            }

            /// <summary> 
            /// Menu pro výpis
            /// </summary>
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" ╔════════════════════════════════════════╗");
            Console.WriteLine(" ║              ÚPRAVA KARTY              ║");
            Console.WriteLine(" ╠════════════════════════════════════════╣");
            Console.ResetColor();

            VypisPolozkuUpravy("0", "Jméno držitele", ConsoleColor.DarkBlue);
            VypisPolozkuUpravy("1", "Číslo karty", ConsoleColor.Green);
            VypisPolozkuUpravy("2", "Splatnost před lomítkem (MM)", ConsoleColor.Cyan);
            VypisPolozkuUpravy("3", "Splatnost po lomítku (RR)", ConsoleColor.Magenta);
            VypisPolozkuUpravy("4", "CVV", ConsoleColor.Yellow);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" ╚════════════════════════════════════════╝");
            Console.ResetColor();

            Console.Write("\n  Co chcete změnit: ");

            switch (Console.ReadKey().Key)
            {
                case ConsoleKey.D0:
                case ConsoleKey.NumPad0:
                    jmeno(nalezena);
                    break;
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    cislo(nalezena);
                    break;
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    splat1(nalezena);
                    break;
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    splat2(nalezena);
                    break;
                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Cvv(nalezena);
                    break;
            }
            /// <summary>
            /// Uložení do souboru 
            /// </summary>
            AccountStorage.SaveCards(seznamKaret);
            Console.ReadKey();

            /// <summary>
            /// Funkce které se povolají při daných case 
            /// </summary>
            void jmeno(Cards drzitel)
            {   
                string novejmeno = null;
                while (string.IsNullOrWhiteSpace(novejmeno))
                {
                    Console.WriteLine("\nZadejte nové jméno držitele");
                    novejmeno = Console.ReadLine();
                }
                drzitel.JmenoMajitele = novejmeno;
            }
            void cislo(Cards sestnact)
            {
                string novecislo = null;
                while (novecislo == null)
                {
                    Console.WriteLine("\nNapište nové 16 místné číslo");
                    string vstup = Console.ReadLine();
                    if (vstup != null && vstup.Length is 16 && vstup.All(char.IsAsciiDigit))
                    {
                        Console.WriteLine("Číslo bylo úspěšně přidané");
                        novecislo = vstup;
                    }
                }
                sestnact.CisloKarty = novecislo;
            }
            void splat1(Cards splatnost)
            {
                string novaplat = null;
                while (novaplat == null)
                {
                    Console.WriteLine("\nNapište nové 2 místné číslo před lomítkem(/)");
                    string vstup = Console.ReadLine();
                    if (vstup != null && vstup.Length is 2 && vstup.All(char.IsAsciiDigit))
                    {
                        Console.WriteLine("Číslo bylo úspěšně přidané");
                        novaplat = vstup;
                    }
                }
                splatnost.DatumPlat1 = novaplat;
            }
            void splat2(Cards splatnost)
            {
                string novaplat2 = null;
                while (novaplat2 == null)
                {
                    Console.WriteLine("\nNapište nové 2 místné číslo za lomítkem(/)");
                    string vstup = Console.ReadLine();
                    if (vstup != null && vstup.Length is 2 && vstup.All(char.IsAsciiDigit))
                    {
                        Console.WriteLine("Číslo bylo úspěšně přidané");
                        novaplat2 = vstup;
                    }
                }
                splatnost.DatumPlat2 = novaplat2;
            }
            void Cvv(Cards cisloCvv)
            {
                string bezpecnostniCislo = null;
                while (bezpecnostniCislo == null)
                {
                    Console.WriteLine("\nNapište nové 3 místné číslo");
                    string vstup = Console.ReadLine();
                    if (vstup != null && vstup.Length is 3 && vstup.All(char.IsAsciiDigit))
                    {
                        Console.WriteLine("Číslo bylo úspěšně přidané");
                        bezpecnostniCislo = vstup;
                    }
                }
                cisloCvv.Cvv = bezpecnostniCislo;
            }
        }
    }
}
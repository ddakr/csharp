namespace manažer_hesel
{
    internal class Cards
    {
        /// <summary>
        /// Vykreslí menu správy karet a zpracuje volbu uživatele.
        /// </summary>
        public static void drawMenuCards(User user)   // User = tvoje třída uživatele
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
            VypisPolozku("3", "Smazat kartu", ConsoleColor.Blue);
            VypisPolozku("4", "Upravit kartu", ConsoleColor.Magenta);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╟────────────────────────────────╢");
            Console.ResetColor();

            VypisPolozku("0", "Odhlásit se", ConsoleColor.DarkGray);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╚════════════════════════════════╝");
            Console.ResetColor();

            Console.Write("\n  Vyberte možnost: ");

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
                    //user.showCards();
                    break;
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Console.Clear();
                    //user.deleteCard();
                    break;
                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Console.Clear();
                    //user.editCards();
                    break;
                default:
                    Console.Clear();
                    break;
            }
        }

        private static void VypisPolozku(string cislo, string text, ConsoleColor barva)
        {
            Console.ForegroundColor = barva;
            Console.WriteLine($" ║  [{cislo}] {text}");
            Console.ResetColor();
        }
        /// <summary>
        /// přidání karty 
        /// </summary>
        public static Card addCard() 
        {
            /// <summary>
            /// Proměnné 
            /// </summary>
           string cisloKarty = null;
           string jmenoMajitele = null;
           /// <summary>
           /// datum splatnosti1 tvori cislo pred lomitkem a datum splatnosti2 tvori cislo za lomitkem
           /// </summary>
           string datumPlat1 = null;
           string datumPlat2 = null;
           string cvv = null;

            /// <summary>
            /// kontrola jména držitele karty 
            /// </summary>
           while(string.IsNullOrWhiteSpace(jmenoMajitele))
            {
              Console.WriteLine("Vypiš jméno držitele karty:");
              jmenoMajitele = Console.ReadLine();

            }
           while(cisloKarty == null)
            {
                Console.WriteLine("Vypište čislo karty (16 místné):");
                string cislo = Console.ReadLine();

                if(cislo.Length == 16 && cislo.All(char.IsDigit))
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
            return new Card
            {
                JmenoMajitele = jmenoMajitele,
                CisloKarty = cisloKarty,
                DatumPlatnosti = datumPlat1 + "/" + datumPlat2,
                Cvv = cvv
            };

            
        }
        /// <summary>
        /// zobrazit karty
        /// </summary>
    }
}   
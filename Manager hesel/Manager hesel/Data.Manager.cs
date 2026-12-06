using System.Text.Json;

namespace manažer_hesel
{
    /// <summary>
    /// Ukládání a načítání účtů a karet do jednoho souboru data.json.
    /// </summary>
    internal static class AccountStorage
    {
        private const string Cesta = "data.json";

        /// <summary>
        /// Načte celý obsah data.json. Pokud soubor neexistuje, vrátí prázdná data.
        /// Zvládne i starý formát, kde byl v souboru jen seznam účtů.
        /// </summary>
        private static DataStore Load()
        {
            if (!File.Exists(Cesta))
            {
                return new DataStore();
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string json = File.ReadAllText(Cesta);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new DataStore();
            }

            // starý formát: soubor začíná [ (jen pole účtů)
            if (json.TrimStart().StartsWith("["))
            {
                var stareUcty = JsonSerializer.Deserialize<List<Account>>(json, options);
                return new DataStore { Accounts = stareUcty ?? new List<Account>() };
            }

            return JsonSerializer.Deserialize<DataStore>(json, options) ?? new DataStore();
        }

        private static void Save(DataStore store)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(store, options);
            File.WriteAllText(Cesta, json);
        }

        /// <summary>
        /// Uloží seznam účtů. Karty v souboru zůstanou beze změny.
        /// </summary>
        public static void SaveAccounts(List<Account> accounts)
        {
            DataStore store = Load();
            store.Accounts = accounts;
            Save(store);
        }

        /// <summary>
        /// Načte seznam účtů. Pokud soubor neexistuje, vrátí prázdný seznam.
        /// </summary>
        public static List<Account> LoadAccounts()
        {
            return Load().Accounts;
        }

        /// <summary>
        /// Uloží seznam karet. Účty v souboru zůstanou beze změny.
        /// </summary>
        public static void SaveCards(List<Card> cards)
        {
            DataStore store = Load();
            store.Cards = cards;
            Save(store);
        }

        /// <summary>
        /// Načte seznam karet. Pokud soubor neexistuje, vrátí prázdný seznam.
        /// </summary>
        public static List<Card> LoadCards()
        {
            return Load().Cards;
        }
    }
}
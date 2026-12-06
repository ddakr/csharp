namespace manažer_hesel
{
    internal class User
    {
        private List<Account> _accounts;

        public User()
        {
            _accounts = AccountStorage.LoadAccounts();
        }

        //přidání účtu 
        public void addAccount()
        {
            string serviceName = null;
            string accountName = null;
            string password = null;
            string email = null;

            //kontrola zda uživatel zadal všechny údaje
            while (string.IsNullOrWhiteSpace(serviceName))
            {
                Console.WriteLine("zadejte nazev služby:");
                serviceName = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(accountName))
            {
                Console.WriteLine("zadejte nazev účtu:");
                accountName = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("zadejte heslo:");
                password = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("zadejte email:");
                email = Console.ReadLine();
            }

            Account newAccount = new Account(serviceName, accountName, password, email);
            _accounts.Add(newAccount);
            AccountStorage.SaveAccounts(_accounts);   // uložení

            Console.Clear();
        }
        /// <summary>
        /// Upravení účtu
        /// </summary>
        public void editAccounts()
        {   /// <summary>
            /// foreach cyklus pro zobrazení všech účtů
            /// </summary>
            foreach (Account account in _accounts)
            {
                Console.WriteLine($" Uživatelske jmeno : {account.Username}");
            }

            Console.Write("Zadejte název účtu, který chcete upravit: ");
            string accountName = Console.ReadLine();
            Account accountToEdit = _accounts.Find(a => a.Username == accountName);
            /// <summary>
            /// Pokud je účet nalezen, uživatel zadá nové údaje a účet se upraví, pokud ne, vypíše se hláška, že účet nebyl nalezen
            /// </summary>
            if (accountToEdit != null)
            {
                Console.Write("Nové uživatelské jméno: ");
                string newUsername = Console.ReadLine();
                Console.Write("Nový e-mail: ");
                string newEmail = Console.ReadLine();
                Console.Write("Nové heslo: ");
                string newPassword = Console.ReadLine();

                accountToEdit.Username = newUsername;
                accountToEdit.Email = newEmail;
                accountToEdit.Password = newPassword;
                AccountStorage.SaveAccounts(_accounts);   // uložení

                Console.WriteLine("Účet byl úspěšně upraven");
            }
            else
            {
                Console.WriteLine("Účet s tímto názvem nebyl nalezen.");
            }
            Console.WriteLine("Stiskni libovolnou klávesu...");
            Console.ReadKey();
            Console.Clear();
        }
        /// <summary>
        /// Smazání účtu
        /// </summary>
        public void deleteAccounts()
        {   /// <summary>
            /// foreach cyklus pro zobrazení všech účtů
            /// </summary>
            foreach (Account account in _accounts)
            {
                Console.WriteLine($" Uživatelske jmeno : {account.Username}");
            }

            Console.Write("Zadejte název účtu, který chcete odstranit: ");
            string accountName = Console.ReadLine();
            Account accountTodelete = _accounts.Find(a => a.Username == accountName);
            /// <summary>
            /// Pokud je účet nalezen, uživatel zadá nové údaje a účet se upraví, pokud ne, vypíše se hláška, že účet nebyl nalezen
            /// </summary>
            if (accountTodelete != null)
            {
                _accounts.Remove(accountTodelete);
                AccountStorage.SaveAccounts(_accounts);   // uložení
                Console.WriteLine("Účet byl úspěšně odstraněn.");
            }
            else
            {
                Console.WriteLine("Účet s tímto názvem nebyl nalezen.");
            }
            Console.WriteLine("Stiskni libovolnou klávesu...");
            Console.ReadKey();
            Console.Clear();
        }
        /// <summary>
        /// Zobrazení účtů
        /// </summary>
        public void showAccounts()
        {   /// <summary>
            /// foreach cyklus pro zobrazení všech účtů
            /// </summary>
            Console.WriteLine("Seznam účty:");
            foreach (var account in _accounts)
            {
                Console.WriteLine($"Název služby : {account.ServiceName}, Uživatelske jmeno : {account.Username}, E-mail: {account.Email}, Heslo: {account.Password}");
            }
            Console.WriteLine("Stiskněte libovolnou klavesu pro navrat do menu");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
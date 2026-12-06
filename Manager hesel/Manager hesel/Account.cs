
namespace manažer_hesel
{   /// <summary>
    /// Třída Account reprezentuje účet uživatele s informacemi o službě, uživatelském jménu, heslu a e-mailu.
    /// </summary>
    public class Account
    {   /// <summary>
        /// Vlastnosti třídy Account zahrnují název služby, uživatelské jméno, heslo a e-mail. Tyto vlastnosti jsou definovány jako veřejné a umožňují získání a nastavení hodnot. Konstruktor třídy Account přijímá čtyři parametry (název služby, uživatelské jméno, heslo a e-mail) a inicializuje odpovídající vlastnosti. Tato třída slouží k reprezentaci jednotlivých účtů uživatele a jejich uchovávání v seznamu účtů.
        /// </summary>
        /// <param name="serviceName"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="email"></param>
        public string ServiceName { get; set; }
        public string Username { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }
        /// <summary>
        /// Konstruktor třídy Account přijímá čtyři parametry (název služby, uživatelské jméno, heslo a e-mail) a inicializuje odpovídající vlastnosti. Tato třída slouží k reprezentaci jednotlivých účtů uživatele a jejich uchovávání v seznamu účtů.
        /// </summary>
        /// <param name="serviceName"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="email"></param>
        public Account(string serviceName, string username, string password, string email)
        {   
            ServiceName = serviceName;
            Username = username;
            Password = password;
            Email = email;
        }
    }
}

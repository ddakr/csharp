

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manažer_hesel
{   /// <summary>
    /// Třída Login slouží k autentizaci uživatele. Obsahuje metodu Authenticate, která ověřuje zadané uživatelské jméno a heslo proti předdefinovaným hodnotám. Pokud jsou zadané údaje správné, metoda vrací true, jinak vrací false. Třída je určena pro jednoduché přihlašování do aplikace a může být rozšířena o další funkce, jako například ukládání uživatelských údajů nebo integraci s databází.
    /// </summary>
    internal class Login
    {
        private string _username = "admin";

        private string _password = "1234";
        /// <summary>
        /// Metoda Authenticate ověřuje zadané uživatelské jméno a heslo proti předdefinovaným hodnotám. Pokud jsou zadané údaje správné, metoda vrací true, jinak vrací false. Tato metoda je určena pro jednoduché přihlašování do aplikace a může být rozšířena o další funkce, jako například ukládání uživatelských údajů nebo integraci s databází.          
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Authenticate (string username, string password)
        {
            if (username == _username && password == _password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

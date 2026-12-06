using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

// ── Model ────────────────────────────────────────────────────────────────────

class Hra
{
    [JsonPropertyName("Nazev")]
    public string Nazev { get; set; } = "";

    [JsonPropertyName("Cena")]
    public double Cena { get; set; }

    [JsonPropertyName("Skladem")]
    public int Skladem { get; set; }
}

// ── Pomocná třída pro barevný výpis ─────────────────────────────────────────

static class Konsole
{
    public static void Vypis(string text, ConsoleColor barva)
    {
        Console.ForegroundColor = barva;
        Console.Write(text);
        Console.ResetColor();
    }

    public static void RadekBarva(string text, ConsoleColor barva)
    {
        Console.ForegroundColor = barva;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}

// ── Program ──────────────────────────────────────────────────────────────────

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = true;

        // ── 1. Načtení souboru ────────────────────────────────────────────────

        string cesta = "sklad.json";

        if (!File.Exists(cesta))
        {
            Konsole.RadekBarva($"  Chyba: Soubor '{cesta}' nebyl nalezen.", ConsoleColor.Red);
            return;
        }

        string json = File.ReadAllText(cesta);
        List<Hra>? hry = JsonSerializer.Deserialize<List<Hra>>(json);

        if (hry == null || hry.Count == 0)
        {
            Konsole.RadekBarva("  Soubor je prázdný nebo má neplatný formát.", ConsoleColor.Red);
            return;
        }

        // ── 2. Hlavička ───────────────────────────────────────────────────────

        Console.Clear();
        Konsole.RadekBarva("  ╔══════════════════════════════════════════════════════╗", ConsoleColor.Cyan);
        Konsole.RadekBarva("  ║        🎮  INVENTURA SKLADU – HRYSHOP  🎮            ║", ConsoleColor.Cyan);
        Konsole.RadekBarva("  ╚══════════════════════════════════════════════════════╝", ConsoleColor.Cyan);
        Console.WriteLine();

        // ── 3. Výpis všech her ────────────────────────────────────────────────

        Konsole.RadekBarva("  📋  SEZNAM HER:", ConsoleColor.Yellow);
        Konsole.RadekBarva("  " + new string('─', 54), ConsoleColor.DarkGray);

        foreach (Hra h in hry)
        {
            Console.Write("  ");

            if (h.Skladem == 0)
            {
                Konsole.Vypis($"  {h.Nazev,-30}", ConsoleColor.DarkGray);
                Konsole.Vypis($" {h.Cena,8:N2} Kč", ConsoleColor.DarkGray);
                Konsole.RadekBarva("  ⚠️  [VYPRODÁNO]", ConsoleColor.Red);
            }
            else
            {
                Konsole.Vypis($"  {h.Nazev,-30}", ConsoleColor.White);
                Konsole.Vypis($" {h.Cena,8:N2} Kč", ConsoleColor.Green);
                Console.WriteLine();
            }
        }

        Konsole.RadekBarva("  " + new string('─', 54), ConsoleColor.DarkGray);
        Console.WriteLine();

        // ── 4. Statistiky ─────────────────────────────────────────────────────

        double celkovaHodnota = hry.Sum(h => h.Cena * h.Skladem);
        Hra nejdrazsi = hry.OrderByDescending(h => h.Cena).First();

        Konsole.RadekBarva("  📊  STATISTIKY:", ConsoleColor.Yellow);
        Konsole.RadekBarva("  " + new string('─', 54), ConsoleColor.DarkGray);

        Console.Write("  Celková hodnota skladu:  ");
        Konsole.RadekBarva($"{celkovaHodnota,12:N2} Kč", ConsoleColor.Green);

        Console.Write("  Nejdražší hra:           ");
        Konsole.Vypis(nejdrazsi.Nazev, ConsoleColor.Magenta);
        Console.Write(" (");
        Konsole.Vypis($"{nejdrazsi.Cena:N2} Kč", ConsoleColor.Green);
        Console.WriteLine(")");

        Konsole.RadekBarva("  " + new string('─', 54), ConsoleColor.DarkGray);
        Console.WriteLine();

        // ── 5. Vyhledávací smyčka ─────────────────────────────────────────────

        Konsole.RadekBarva("  🔍  VYHLEDÁVÁNÍ  (pro ukončení stiskni ESC)", ConsoleColor.Yellow);
        Konsole.RadekBarva("  " + new string('─', 54), ConsoleColor.DarkGray);

        while (true)
        {
            Console.WriteLine();
            Konsole.Vypis("  Zadejte název hry: ", ConsoleColor.Cyan);

            string hledany = "";
            while (true)
            {
                ConsoleKeyInfo klavesa = Console.ReadKey(intercept: true);

                if (klavesa.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    Console.WriteLine();
                    Konsole.RadekBarva("  👋  Program ukončen. Nashledanou!", ConsoleColor.DarkCyan);
                    Console.WriteLine();
                    return;
                }
                else if (klavesa.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (klavesa.Key == ConsoleKey.Backspace)
                {
                    if (hledany.Length > 0)
                    {
                        hledany = hledany[..^1];
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    hledany += klavesa.KeyChar;
                    Console.Write(klavesa.KeyChar);
                }
            }

            Hra? nalezena = hry.FirstOrDefault(
                h => h.Nazev.Equals(hledany, StringComparison.OrdinalIgnoreCase));

            if (nalezena != null)
            {
                Console.Write("  ✅  ");
                Konsole.Vypis(nalezena.Nazev, ConsoleColor.Magenta);
                Console.Write(" – skladem: ");
                ConsoleColor barvaKusu = nalezena.Skladem == 0 ? ConsoleColor.Red : ConsoleColor.Green;
                Konsole.Vypis($"{nalezena.Skladem} ks", barvaKusu);
                Console.WriteLine();
            }
            else
            {
                Konsole.RadekBarva("  ❌  Hra nenalezena.", ConsoleColor.Red);
            }
        }
    }
}
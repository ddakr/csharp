//string[] lines = File.ReadAllLines("list.txt");


//lines[2] = "Toto je jiný řádek";

//File.WriteAllLines("list.txt", lines);

//// Uživatel zadá číslo řádku
//// Uživatel zadá text, který chce na tomto řádku napsat
////Progrma uloži text na požadovaný řádek
////Uživatel může přepisovat řádky stále dokola - cyklus
//// Po stisknutí klavesy ESC se program ukonci
////Po stisknutí klavesy v se zobrazi seznam
////PO stisknuti klavesy w se zapíše do souboru

//ConsoleKey key = 0;
//do
//{
//    key = Console.ReadKey().Key;

//    if (key == ConsoleKey.Escape)
//    {
//        break;
//    }

//    if (key == ConsoleKey.W)
//    {
//        Console.WriteLine("\nZadej řadek");
//        int radek = int.Parse(Console.ReadLine());

//        Console.WriteLine("Zadej text");
//        string text = Console.ReadLine();

//        lines[radek] = text;
//    }

//    if (key == ConsoleKey.V)
//    {


//    }

//} while (true);

string path = "lists.txt";
string[] lines = File.ReadAllLines(path);

ConsoleKey key;

do
{
    Console.WriteLine("\nW = změnit řádek | V = vypsat | S = uložit | A = přidat řádek | ESC = konec");
    key = Console.ReadKey(true).Key;

    if (key == ConsoleKey.W)
    {
        Console.Write("Zadej číslo řádku: ");
        if (!int.TryParse(Console.ReadLine(), out int radek))
        {
            Console.WriteLine("Neplatné číslo.");
            continue;
        }

        if (radek < 0 || radek >= lines.Length)
        {
            Console.WriteLine("Řádek mimo rozsah.");
            continue;
        }

        Console.Write("Zadej text: ");
        string text = Console.ReadLine();

        lines[radek] = text;
        Console.WriteLine("Řádek změněn (zatím jen v paměti).");
    }

    if (key == ConsoleKey.V)
    {
        Console.WriteLine("\n--- OBSAH SOUBORU ---");
        for (int i = 0; i < lines.Length; i++)
        {
            Console.WriteLine($"{i}: {lines[i]}");
        }
    }

    if (key == ConsoleKey.S)
    {
        File.WriteAllLines(path, lines);
        Console.WriteLine("Soubor uložen.");
    }

    // Po stisknutí klávesy A se vloží nový řádek na konec souboru
    if (key == ConsoleKey.A)
    {
        Console.Write("Zadej text nového řádku: ");
        string novyRadek = Console.ReadLine();

        Array.Resize(ref lines, lines.Length + 1);
        lines[lines.Length - 1] = novyRadek;

        Console.WriteLine("Nový řádek přidán (zatím jen v paměti).");
    }

} while (key != ConsoleKey.Escape);

Console.WriteLine("Program ukončen.");
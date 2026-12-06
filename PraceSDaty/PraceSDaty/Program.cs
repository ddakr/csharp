/*

string [] file = File.ReadAllLines("customers.csv");

int i = 0;
foreach (string line in file)
{
    string[] cells = line.Split(',');
   Console.WriteLine(cells[0].PadLeft(6) + "| " + cells[1].PadRight(20) + " | " + cells[2].PadRight(20) + "| " + cells[3].PadRight(20) + "| " + cells[4].PadRight(20) + "| " + cells[5].PadRight(20));

   if(i == 0)
    {
        Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------");
    }
    i++;
}
*/

int cellLenght(string[] _lines, int column)
{
    int maxLength = 0;
    foreach (string line in _lines)
    {
        string[] cells = line.Split(',');
        if (cells[column].Length > maxLength)
        {
            maxLength = cells[column].Length;
        }
    }
    return maxLength;
}

string [] lines = File.ReadAllLines("customers.csv");

int i = 0;
foreach (string line in lines)
{
    int nameLength = cellLenght(lines, 2);
    int supernameLength = cellLenght(lines, 3);
    int companyLength = cellLenght(lines, 4);
    int cityLength = cellLenght(lines, 5);
    int countryLength = cellLenght(lines, 6);
    int phoneLength1 = cellLenght(lines, 7);
    int phoneLength2 = cellLenght(lines, 8);
    int emailLength = cellLenght(lines, 9);
    int subscribtionLength = cellLenght(lines, 10);
    int datelenght = cellLenght(lines, 11);
    
    string[] cells = line.Split(',');

    //Console.Write(cells[0].PadLeft(6) + " | " + cells[1]);
    Console.Write(" | " + cells[2].PadRight(nameLength));
    Console.Write(" | " + cells[3].PadRight(supernameLength));
    Console.Write(" | " + cells[4].PadRight(companyLength));
    Console.Write(" | " + cells[5].PadRight(cityLength));
    Console.Write(" | " + cells[6].PadRight(countryLength));
    Console.Write(" | " + cells[7].PadRight(phoneLength1));
    Console.Write(" | " + cells[8].PadRight(phoneLength2));
    Console.Write(" | " + cells[9].PadRight(emailLength));
    Console.Write(" | " + cells[10].PadRight(subscribtionLength));
    Console.Write(" | " + cells[11].PadRight(datelenght));
    
    Console.WriteLine();

   if(i == 0)
    {
        Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------");
    }
    i++;
    
}

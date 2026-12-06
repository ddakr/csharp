string[] alphabet1 =
{
    "a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
    "k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
    "u", "v", "w", "x", "y", "z"
};

string[] alphabet2 = 
{
    "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
    "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
    "U", "V", "W", "X", "Y", "Z"
};

string movechar(string message,char letter, int offset)
{
    string[] alph = alphabet1;
    if (char.IsUpper(letter))
    {
        alph = alphabet2;
    }

    int index = Array.IndexOf(alph, letter.ToString());
    if (index == -1) // letter not in alphabet
        return message;
    
    int newIndex = (index + offset) % alph.Length;
    if (newIndex < 0)
        newIndex += alph.Length;
    
    return message + alph[newIndex];
}

string encrycpt(string message, int offset)
{
    string encryptedMessage = "";

    foreach (char letter in message)
    {
        encryptedMessage = movechar(encryptedMessage, letter, offset);
    }

    return encryptedMessage;
}
string decrypt(string message, int offset)
{
    string decryptedMessage = "";

    foreach (char letter in message)
    {
        decryptedMessage = movechar(decryptedMessage, letter, -offset);
    }

    return decryptedMessage;
}

string inputMessage = "";
do
{
    Console.WriteLine("Zadejte zprávu k dešifrování: ");
    inputMessage = Console.ReadLine();
}while (inputMessage == "" || inputMessage == null);

int inputOffset = 0;
do
{
    Console.WriteLine("Źadejte posunuti: ");
    try
    {
        inputOffset = int.Parse(Console.ReadLine());
    }catch {}
}while (inputOffset == 0);
string encryptedMessage = encrycpt(inputMessage, inputOffset);
string decryptedMessage = decrypt(encryptedMessage, inputOffset);
Console.WriteLine($"Zašifrovaná zpráva s posunem: {inputOffset} {encryptedMessage}");
Console.WriteLine($"Dešifrovaná zpráva s posunem: {inputOffset} {decryptedMessage}");
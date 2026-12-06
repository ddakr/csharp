// Kontrola minimální délky hesla
bool passwordMinLength(string password, int length = 10)
{
    if (password.Length < length)
    {
        Console.WriteLine("Heslo je příliš krátké!");
        return false;
    }
 
    return true;
}
// Obsahuje heslo alespoň 1 číslo?
bool passwordContainsDigit(string password)
{
    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {   
            return true;
        }
    }
            Console.WriteLine("Heslo neobsahuje žádné číslo!");
    return false;
}
 
// Obsahuje heslo alespoň jeden speciální znak (+, -, *, ...)
bool passwordContainsSpecial(string password)
{
    foreach (char c in password)
    {
        if (char.IsLetterOrDigit(c) == false) 
        {
            return true;
        }
    }
            Console.WriteLine("Heslo neobsahuje žádný specialní symbol!");
    return false;
}
 
// Obsahuje heslo alespoň jedno velké písmeno
bool passwordContainsUpperCase(string password)
{
    foreach (char c in password)
    {
        if (char.IsUpper(c))
        {

            return true;
        }
    }
            Console.WriteLine("Heslo neobsahuje žádné velké písmeno!");
    return false;
}
 
// Obsahuje heslo alespoň jedno malé písmeno
bool passwordContainsLowerCase(string password)
{
    foreach (char c in password)
    {
        if (char.IsLower(c))
        {
            return true;
        }
    }
            Console.WriteLine("Heslo neobsahuje žádné malé písmeno!");
    return false;
}
 

 
string input = "";
do
{
    input = Console.ReadLine();
} while (isPasswordStrong(input) == false);
 
Console.WriteLine("Heslo je OK");

// Kontrola síly hesla

bool isPasswordStrong(string password)
{
    bool test1 = passwordMinLength(password);
    bool test2 = passwordContainsDigit(password);
    bool test3 = passwordContainsSpecial(password);
    bool test4 = passwordContainsUpperCase(password);
    bool test5 = passwordContainsLowerCase(password);

    if (test1 && test2 && test3 && test4 && test5)
    {
        return true;
    }
    
    
        return false;
    
}









int soucet(int cislo1, int cislo2)
{
    return cislo1 + cislo2;
}

Console.WriteLine(soucet(10, 20));
/*
int soucetA(int cislo1, int cislo2)
{
    return (cislo1 + cislo2) *2;
}

Console.WriteLine(soucetA(10, 20));
*/

void pozdrav()
{
    Console.WriteLine("Zdravím, simsa boii!");
}

pozdrav();

bool jeSude(int cislo)
{
    return cislo % 2 == 0;
}

Console.WriteLine("Je číslo 20 sudé? " + jeSude(20));

/*
int obsah(int a , int b)
{
    return (a * b);
}

int obvod(int a, int b)
{
    return 2 * (a + b);
}
Console.WriteLine("a = 10cm, b = 20cm");
Console.WriteLine("Obsah obdelniku: " + obsah(10, 20));
Console.WriteLine("obvod obdelniku: " + obvod(10, 20));
*/
double CalcB(double a, double c)
{
    return Math.Sqrt(c * c - a * a);
}


double obsah(double a, double b, double c)
{
    return (a + b + c);
}

double obvod(double a, double b)
{
    return (a * b) / 2;
}

double UhelAlpha(double a,double c)
{
    return Math.Asin(a / c);
}

double UhelBeta(double b, double c)
{
    return Math.Asin(b / c);
}

double a = 5;
double c = 10;

double b = CalcB(a, c);


Console.WriteLine($"b = {Math.Round(b, 2)} cm");

Console.WriteLine("Obsah trojuhelnik: " + obsah(5, 8.66,10));
Console.WriteLine("obvod trojuhelnik: " + obvod(5, 8.66));
Console.WriteLine( "Uhel alpha: " + Math.Round(UhelAlpha(5, 10) * 180 / Math.PI, 2) + "°");
Console.WriteLine("Uhel Beta: " + Math.Round(UhelBeta(8.66, 10) * 180 / Math.PI, 2) + "°");

const string Digits = "0123456789ABCDEF";
const int FractionDigits = 12;

Console.Write("Numarul: ");
string number = (Console.ReadLine() ?? "").Trim().ToUpper();

Console.Write("Baza initiala (2-16): ");
if (!int.TryParse(Console.ReadLine(), out int base1) || base1 < 2 || base1 > 16)
{
    Console.WriteLine("Baza trebuie sa fie intre 2 si 16.");
    return;
}

Console.Write("Baza destinatie (2-16): ");
if (!int.TryParse(Console.ReadLine(), out int base2) || base2 < 2 || base2 > 16)
{
    Console.WriteLine("Baza trebuie sa fie intre 2 si 16.");
    return;
}

bool negative = number.StartsWith("-");
if (negative || number.StartsWith("+"))
{
    number = number[1..];
}

number = number.Replace(',', '.');
int point = number.IndexOf('.');
if (number == "" || point != number.LastIndexOf('.') || point == number.Length - 1)
{
    Console.WriteLine("Numarul introdus nu este valid.");
    return;
}

string integerPart = point == -1 ? number : number[..point];
string fractionPart = point == -1 ? "" : number[(point + 1)..];

if (integerPart == "")
{
    integerPart = "0";
}

// Convert the whole part to a decimal number.
decimal whole = 0;
foreach (char character in integerPart)
{
    int digit = Digits.IndexOf(character);
    if (digit < 0 || digit >= base1)
    {
        Console.WriteLine($"Cifra {character} nu este valida in baza {base1}.");
        return;
    }

    whole = whole * base1 + digit;
}

// Convert the fractional part to a decimal fraction.
decimal fraction = 0;
decimal place = 1;
foreach (char character in fractionPart)
{
    int digit = Digits.IndexOf(character);
    if (digit < 0 || digit >= base1)
    {
        Console.WriteLine($"Cifra {character} nu este valida in baza {base1}.");
        return;
    }

    place /= base1;
    fraction += digit * place;
}

// Convert the whole part from decimal to the destination base.
string result = "";
if (whole == 0)
{
    result = "0";
}
else
{
    while (whole > 0)
    {
        int remainder = (int)(whole % base2);
        result = Digits[remainder] + result;
        whole = decimal.Truncate(whole / base2);
    }
}

// Convert the fractional part by repeatedly multiplying it by the new base.
if (fraction > 0)
{
    result += ".";

    for (int i = 0; i < FractionDigits && fraction > 0; i++)
    {
        fraction *= base2;
        int digit = (int)fraction;
        result += Digits[digit];
        fraction -= digit;
    }

    if (fraction > 0)
    {
        result += "...";
    }
}

if (negative && result != "0")
{
    result = "-" + result;
}

Console.WriteLine("Rezultat: " + result);

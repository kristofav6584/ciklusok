Console.WriteLine("Adj meg egy számot: ");
int szam = int.Parse(Console.ReadLine());
Console.WriteLine("Adj meg még egy számot: ");
int szam1 = int.Parse(Console.ReadLine());
if (szam < szam1)
    Console.WriteLine($"Az első szám {szam1}, a két szám között {szam1 - szam - 1} szám van");
else if (szam > szam1)
    Console.WriteLine($"Az első szám {szam}, a két szám között {szam - szam1 - 1} szám van");

Console.WriteLine("--------------------------------------------------------------------------");

List<int> legtobb = new List<int>();
int szam2;

Console.WriteLine("Adj meg egy számot: ");
szam2 = int.Parse(Console.ReadLine());

while (szam2 != 0)
{
    legtobb.Add(szam2);

    Console.WriteLine("Adj meg egy másik számot: ");
    szam2 = int.Parse(Console.ReadLine());
}

int legtobbSzam = legtobb[0];
int legtobbDb = 1;

for (int i = 0; i < legtobb.Count; i++)
{
    int currentSzam = legtobb[i];
    int count = 0;

    for (int j = 0; j < legtobb.Count; j++)
    {
        if (legtobb[j] == currentSzam)
            count++;
    }

    if (count > legtobbDb)
    {
        legtobbDb = count;
        legtobbSzam = currentSzam;
    }
}

Console.WriteLine($"A legtöbbször megadott szám: {legtobbSzam}");

Console.WriteLine("-----------------------------------------------------------");

List<int> szamok = new List<int>();

for (int i = 0; i < 10; i++)
{
    Console.Write("Adj meg egy számot: ");
    int szam3 = int.Parse(Console.ReadLine());
    szamok.Add(szam3);
}

Console.WriteLine("Páros számok:");
for (int i = 0; i < szamok.Count; i++)
{
    if (szamok[i] % 2 == 0)
        Console.WriteLine(szamok[i]);
}

Console.WriteLine("Páratlan számok:");
for (int i = 0; i < szamok.Count; i++)
{
    if (szamok[i] % 2 != 0)
        Console.WriteLine(szamok[i]);
}

Console.WriteLine("---------------------------------------------------------");

int db = 0;
string szo;

Console.WriteLine("Adj meg szavakat:");

while (true)
{
    szo = Console.ReadLine();

    if (szo == "vége")
        break;

    if (szo.Length > 5)
        db++;
}

Console.WriteLine($"Összesen {db}db  öt karakternél hosszabb szót adtál meg.");

Console.WriteLine("-----------------------------------------------------");

int[] szamok1 = new int[5];
int osszeg = 0;
int darab = 0;

Console.WriteLine("Add meg a jegyeid: ");

while (true)
{
    int jegy = int.Parse(Console.ReadLine());

    if (jegy == -1)
        break;

    szamok[jegy - 1]++;
    osszeg += jegy;
    darab++;
}


double atlag = (double)osszeg / darab;

Console.WriteLine($"Átlag: {atlag:F2}");

Console.WriteLine("----------------------------------------------------");

Console.Write("Adj meg egy számot egytől tízig: ");
int szam4 = int.Parse(Console.ReadLine());


Console.WriteLine($"itt a {szam4} szorzótáblája");

for (int i = 1; i <= 10; i++)
{
    int eredmeny = szam4 * i;
    if (eredmeny % 3 == 0)
    {
        Console.WriteLine($"{szam4} x {i} = {eredmeny}");
    }
}

Console.WriteLine("--------------------------------------------");

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Adj meg az {i}. számot: ");
    int szam5 = int.Parse(Console.ReadLine());

    string pozitivNegativ;  
    if (szam5 >= 0)
        pozitivNegativ = "pozitív";
    else
        pozitivNegativ = "negatív";

    string parosParatlan;
    if (szam5 % 2 == 0)
        parosParatlan = "páros";
    else
        parosParatlan = "páratlan";

    string oszthatoHarommal;
    if (szam5 % 3 == 0)
        oszthatoHarommal = "osztható 3-mal";
    else
        oszthatoHarommal = "nem osztható 3-mal";

    Console.WriteLine($"{szam5}: {pozitivNegativ}, {parosParatlan}, {oszthatoHarommal}.");
}

Console.WriteLine("----------------------------------------------");
string jelszo1 = "";
string jelszo2 = "";

while (true)
{
    Console.Write("Add meg a jelszót: ");
    jelszo1 = Console.ReadLine();

    Console.Write("add meg megint a jelszót: ");
    jelszo2 = Console.ReadLine();

    if (jelszo1 == jelszo2)
    {
        Console.WriteLine("Tovább léphetsz");
        break;
    }
    else
    {
        Console.WriteLine("Próbáld újra");
    }
}

Console.Write("Adj meg bármilyen szöveget: ");
string szoveg = Console.ReadLine();

string visszafele = "";

for (int i = szoveg.Length - 1; i >= 0; i--)
{
    visszafele += szoveg[i];
}

Console.WriteLine("Visszafelé: " + visszafele);

Console.WriteLine("----------------------------");
List<int> szamok5 = new List<int>();

int db1 = 0;

for (int i = 1; i <= 10; i++)
{
    for (int j = 1; j <= 10; j++)
    {
        if (i % j == 0)
        {
            db1++;
        }
    }

    if (db1 <= 2)
    {
        szamok5.Add(i);
    }

    db1 = 0;
}

foreach (var item in szamok5)
{
    Console.WriteLine(item);

}
Console.WriteLine($"{szamok5.Count} prím szám van.");

Console.WriteLine("------------------------------------------");
int döntetlen = 0;
int nyertes = 0;
int vesztes = 0;
Random random = new Random();
int tovabb = 0;
String player;
String computer;
while (tovabb <= 5)
{
    Console.Write("Kérem a választását (kő, papír, olló): ");
    player = Console.ReadLine().ToLower();
    int computerChoice = random.Next(1, 4);
    if (computerChoice == 1)
    {
        computer = "kő";
    }
    else if (computerChoice == 2)
    {
        computer = "papír";
    }
    else
    {
        computer = "olló";
    }
    Console.WriteLine($"A gép választása: {computer}");
    if (player == computer)
    {
        Console.WriteLine("Döntetlen!");
        döntetlen++;
    }
    else if ((player == "kő" && computer == "olló") || (player == "papír" && computer == "kő") || (player == "olló" && computer == "papír"))
    {
        Console.WriteLine("Nyertél!");
        nyertes++;
    }
    else
    {
        Console.WriteLine("Vesztettél!");
        vesztes++;
    }
    tovabb++;
}
Console.WriteLine($"Eredmény: {nyertes} nyertes, {vesztes} vesztes, {döntetlen} döntetlen kört játszottál.");
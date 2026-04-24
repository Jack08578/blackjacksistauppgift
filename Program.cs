
Console.Clear();

Kortlek.Blandany();

Methoder.Medelande(" välkommen  till  blackjack ");

Thread.Sleep(1000);
Methoder.Medelande("registera ditt namn ");


string namn = Console.ReadLine();
List<int> kort = new List<int>();

int totalcards = 0;

Plånbok plånboken = new Plånbok();

Thread.Sleep(1000);
Methoder.Medelande("är du redo för blackjack " + namn + " ");
while (!plånboken.Ärpank())
{
    kort.Clear();
    totalcards = 0;
    Delare dator = new Delare();

    plånboken.Frågainsats();


Thread.Sleep(1000);
Console.WriteLine("korten delas ut:");

Thread.Sleep(1000);
kort.Add(Kortlek.DraKort());
dator.DraKort();
kort.Add(Kortlek.DraKort());
dator.DraKort();

Thread.Sleep(1000);
Console.WriteLine("Delarens öppna kort " + dator.kort[0] + " och ett dolt kort ");

while (true)
{
    
    AddCards();
    kortorten();

    if (totalcards > 21)
    {
        Console.WriteLine("Du är tjock!");
        plånboken.Förlust();
        break;
    }

    Thread.Sleep(1000);
    Console.WriteLine(" " + "skriv in om du vill hit eller stand");

    string input = Console.ReadLine().ToLower();

    if (input == "hit")
    {
        Hit();

    }
    else if (input == "stand")
    {
        Console.WriteLine(" dina kort är " + totalcards);
        break;
    }
}


if (totalcards <= 21)
{
    dator.Spela();

    Thread.Sleep(1000); Console.WriteLine("Resultat");

    if (dator.totalcards > 21)
    {
        Console.WriteLine(" du vann dealern blev tjock ");
        plånboken.Vinst();
    }
    else if (totalcards > dator.totalcards)
    {
        Console.WriteLine("du vann över dealern");
        plånboken.Vinst();
    }
    else if (totalcards < dator.totalcards)
    {
        Console.WriteLine("dealer vinner, du förlora");
        plånboken.Förlust();
    }
    else if (totalcards == dator.totalcards)
    {
        Console.WriteLine("det blev oavgjort");

    }
}


Thread.Sleep(1000);
Console.WriteLine("spelet är över du har " + plånboken.Pengar + " kr kvar ");

    if (plånboken.Ärpank())
    {
        Console.WriteLine("spelet är slut du har inga pengar kvar");
        break;
    }

Thread.Sleep(2200);
Console.Clear();

Console.WriteLine("vill du fortsätta att betta en runda till eller ta ut (ja/nej)");
string fortsätta = Console.ReadLine().ToLower();

if(fortsätta != "ja")
    {
        Console.WriteLine(" du har tagit ut " + plånboken.Pengar + "kr");
        Console.WriteLine(" din skuld att betala tillbaka är " + plånboken.Lånar * 1.25 + " kr ");
        Console.WriteLine(" din totala vinst blir " + (plånboken.Pengar - plånboken.Lånar * 1.25) + " kr");
        break;
    }

}
void Hit()
{
    kort.Add(Kortlek.DraKort());
}
void kortorten()
{
    Console.Write("dina kort:" + " ");
    for (int i = 0; i < kort.Count; i++)
    {
        Console.Write(kort[i]);
        Console.Write(" , ");
    }
    Console.WriteLine(" Poäng: " + totalcards);
}

void AddCards()
{
    int AntalEss = 0;
    totalcards = 0;
    for (int i = 0; i < kort.Count; i++)
    {
        totalcards += kort[i];

        if(kort[i] == 11)
        {
            AntalEss++;
        }
    }

    while(totalcards > 21 && AntalEss > 0)
    {
        totalcards -= 10;
        AntalEss--;
    }
}

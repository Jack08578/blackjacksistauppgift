using System.ComponentModel;
using System.Runtime.ConstrainedExecution;

Console.Clear();
Methoder.Medelande(" välkommen  till  blackjack ");

Thread.Sleep(1000);
Methoder.Medelande("registera ditt namn ");
Random utdelare = new Random();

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
kort.Add(utdelare.Next(1, 12));
dator.DraKort();
kort.Add(utdelare.Next(1, 12));
dator.DraKort();
Thread.Sleep(1000);
Console.WriteLine("Delarens öppna kort " + dator.kort[0] + " och ett dolt kort ");

while (true)
{
    kortorten();
    AddCards();
    if (totalcards > 21)
    {
        Console.WriteLine("Du är tjock!");
        plånboken.Förlust();
        break;
    }

    Thread.Sleep(1000);
    Console.WriteLine(" " + "skriv in om du vill hit eller stand");

    string input = Console.ReadLine();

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
Console.WriteLine("spelet är över du har " + plånboken.pengar + " kr kvar ");

    if (plånboken.Ärpank())
    {
        Console.WriteLine("spelet är slut du har inga pengar kvar");
        break;
    }

Thread.Sleep(3000);
Console.Clear();
Console.WriteLine("vill du fortsätta att betta en runda till eller ta ut (ja/nej)");
string fortsätta = Console.ReadLine();
if(fortsätta != "ja")
    {
        Console.WriteLine(" du har tagit ut " + plånboken.pengar);
        break;
    }

}
void Hit()
{
    kort.Add(utdelare.Next(1, 12));
}
void kortorten()
{
    Console.Write("dina kort:" + " ");
    for (int i = 0; i < kort.Count; i++)
    {
        Console.Write(kort[i]);
        Console.Write(" , ");
    }
}
void Stand()
{
    for (int i = 0; i < kort.Count; i++)
    {

    }
}
void AddCards()
{
    totalcards = 0;
    for (int i = 0; i < kort.Count; i++)
    {
        totalcards += kort[i];
    }
}

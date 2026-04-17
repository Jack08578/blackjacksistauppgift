using System.ComponentModel;
using System.Runtime.ConstrainedExecution;


Methoder.Medelande(" välkommen  till  blackjack ");

Thread.Sleep(1000);
Methoder.Medelande("registera ditt namn ");
Random utdelare = new Random();

string namn = Console.ReadLine();
List<int> kort = new List<int>();


int totalcards = 0;
int pengar = 100;
int insats = 0;

delare dator = new delare();
Thread.Sleep(1000);
Methoder.Medelande("är du redo för blackjack " + namn + " ");



Thread.Sleep(1000);
Console.WriteLine(" du har " + pengar + " kr att spela med ");
Console.WriteLine("hur mycket pengar vill du satsa?");
insats = int.Parse(Console.ReadLine());
if(insats > 100)
{
    Console.WriteLine(" du är för fattig cp ta hand om din ekonomi eller ta ett lån ");
}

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
        pengar -= insats;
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
        pengar += insats;
    }
    else if (totalcards > dator.totalcards)
    {
        Console.WriteLine("du vann över dealern");
        pengar += insats;
    }
    else if (totalcards < dator.totalcards)
    {
        Console.WriteLine("dealer vinner, du förlora");
        pengar -= insats;
    }
    else if (totalcards == dator.totalcards)
    {
        Console.WriteLine("det blev oavgjort");

    }
}

Thread.Sleep(1000);
Console.WriteLine("spelet är över du har " + pengar + " kr kvar ");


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

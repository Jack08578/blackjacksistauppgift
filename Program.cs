using System.ComponentModel;

Methoder.Medelande(" välkommen  till  blackjack ");

Methoder.Medelande("registera ditt namn ");
Random utdelare = new Random();

string namn = Console.ReadLine();
List<int> kort = new List<int>();
kort.Add(utdelare.Next(1, 12));
kort.Add(utdelare.Next(1, 12));

int totalcards = 0;

delare dator = new delare();
Methoder.Medelande("är du redo för blackjack " + namn + " ");

Console.WriteLine("korten delas ut:");

kort.Add(utdelare.Next(1, 12));
dator.DraKort();
kort.Add(utdelare.Next(1, 12));
dator.DraKort();
System.Console.WriteLine("Delarens öppna kort " + dator.kort[0] + " och ett dolt kort ");

while (true)
{
kortorten();
AddCards();
if (totalcards > 21) 
    {
        System.Console.WriteLine("Du är tjock!");
        break;
    }

System.Console.WriteLine(" " + "skriv in om du vill hit eller stand");

string input= Console.ReadLine();

if(input == "hit")
{
    Hit();
   
}
else if(input == "stand")
{
    System.Console.WriteLine( " dina kort är " + totalcards);
    break;
}

if(totalcards >= 21)
    {
        dator.Spela();
        
        Console.WriteLine("Resultat");

        if(dator.totalcards > 21)
        {
            Console.WriteLine(" du vann dealern blev tjock ");
        }
        
    }
}

void Hit()
{
    kort.Add(utdelare.Next(1, 12));
}
void kortorten()
{
    System.Console.Write("dina kort:" + " ");
      for(int i = 0; i < kort.Count; i++)
    { 
        System.Console.Write(kort[i]);
        System.Console.Write(" , ");
    }
}
void Stand()
{
   for(int i = 0; i < kort.Count; i++){
        
    }
}
void AddCards()
{
    totalcards = 0;
    for(int i = 0; i < kort.Count; i++)
    {
        totalcards += kort[i];
    }
}

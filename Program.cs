using System.ComponentModel;

Methoder.Medelande(" välkommen  till  blackjack ");

Methoder.Medelande("registera ditt namn ");
Random utdelare = new Random();

string namn = Console.ReadLine();
List<int> kort = new List<int>();
kort.Add(utdelare.Next(1, 12));
kort.Add(utdelare.Next(1, 12));

int totalcards = 0;


Methoder.Medelande(" är du redo för blackjack " + namn + " ");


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

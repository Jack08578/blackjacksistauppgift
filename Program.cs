
Console.Clear();

Kortlek.Blandany();

Methoder.Medelande(" välkommen  till  blackjack ");

Thread.Sleep(1000);

Console.WriteLine(" hur många ska spela? 1-4 ");
int antalSpelare = int.Parse(Console.ReadLine());

while (antalSpelare < 1 || antalSpelare > 4)
{
    Console.WriteLine(" Du måste välja 1, 2, 3 eller 4 spelare.");
    antalSpelare = int.Parse(Console.ReadLine());
}

List<Spelare> spelareLista = new List<Spelare>();

for (int i = 0; i < antalSpelare; i++)
{
    Console.WriteLine("registera namn för spelare " + (i + 1) + ":");
    string namn = Console.ReadLine();
    Spelare nySpelare = new Spelare(namn);
    spelareLista.Add(nySpelare);
}
while (true) 
{
for (int i = spelareLista.Count - 1; i >= 0; i--)
    {
        if (spelareLista[i].Plånboken.Ärpank())
        {
            Console.WriteLine(spelareLista[i].Namn + " är pank och åker ut ");
            spelareLista.RemoveAt(i);
        }
    }
   if (spelareLista.Count == 0)
    {
        Console.WriteLine(" Alla är panka, spelet är slut ");
        break;
    }
    foreach (Spelare s in spelareLista)
    {
        Console.WriteLine(s.Namn + "s tur att satsa ");
        s.Plånboken.Frågainsats();
        s.Tömkort(); 
    }

    Delare dator = new Delare();


Thread.Sleep(1000);
Console.WriteLine("korten delas ut:");

foreach (Spelare s in spelareLista)
    {
        s.DraKort();
        s.DraKort();
    }
    dator.DraKort();
    dator.DraKort();

Thread.Sleep(1000);
Console.WriteLine("Delarens öppna kort " + dator.kort[0] + " och ett dolt kort ");

foreach (Spelare s in spelareLista)
    {
        Console.WriteLine( s.Namn + "s tur ");
        
        while (s.ÄrTjock == false && s.HarStannat == false)
        {
            s.VisaKort(); 
            
            Thread.Sleep(1000);
            Console.WriteLine(" skriv in om du vill hit eller stand");

            string input = Console.ReadLine().ToLower();

            if (input == "hit")
            {
                s.DraKort(); 
                
                if (s.TotalCards > 21) 
                {
                    s.VisaKort();
                    Console.WriteLine("Du är tjock!");
                    s.Plånboken.Förlust();
                }
            }
            else if (input == "stand")
            {
                s.HarStannat = true;
                Console.WriteLine(" dina kort är " + s.TotalCards);
            }
        }
    }


bool nagonKvar = false;
    foreach (Spelare s in spelareLista)
    {
        if (s.ÄrTjock == false) 
        {
            nagonKvar = true;
        }
    }

    if (nagonKvar == true)
    {
        dator.Spela();
    }

    Thread.Sleep(1000); Console.WriteLine("Resultat");

   foreach (Spelare s in spelareLista)
    {
        if (s.ÄrTjock == true)
        {
             
        }
        else if (dator.totalcards > 21)
        {
            Console.WriteLine(s.Namn + " vann! Dealern blev tjock ");
            s.Plånboken.Vinst();
        }
        else if (s.TotalCards > dator.totalcards)
        {
            Console.WriteLine(s.Namn + " vann över dealern");
            s.Plånboken.Vinst();
        }
        else if (s.TotalCards < dator.totalcards)
        {
            Console.WriteLine("dealer vinner, " + s.Namn + " förlora");
            s.Plånboken.Förlust();
        }
        else if (s.TotalCards == dator.totalcards)
        {
            Console.WriteLine("det blev oavgjort för " + s.Namn);
        }
    }

Thread.Sleep(2200);
Console.Clear();
Thread.Sleep(1000);

    foreach (Spelare s in spelareLista)
    {
        Console.WriteLine("spelet är över, " + s.Namn + " har " + s.Plånboken.Pengar + " kr kvar ");
    }

for (int i = spelareLista.Count - 1; i >= 0; i--)
    {
        Console.WriteLine(spelareLista[i].Namn + ", vill du fortsätta att betta en runda till eller ta ut? (ja/nej)");
        string fortsätta = Console.ReadLine().ToLower();

        if (fortsätta != "ja")
        {
            Console.WriteLine("\n" + spelareLista[i].Namn + " har tagit ut " + spelareLista[i].Plånboken.Pengar + "kr");
            Console.WriteLine(spelareLista[i].Namn + "s skuld att betala tillbaka är " + (spelareLista[i].Plånboken.Lånar * 1.67) + " kr ");
            Console.WriteLine(spelareLista[i].Namn + "s totala vinst blir " + (spelareLista[i].Plånboken.Pengar - spelareLista[i].Plånboken.Lånar * 1.67) + " kr");
            
            spelareLista.RemoveAt(i);
        }
    }
    
    if (spelareLista.Count == 0)
    {
        Console.WriteLine("Alla spelare har lämnat. Spelet avslutas!");
        break; 
    }
}


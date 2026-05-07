
Console.Clear();

Kortlek.Blandany();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("-----------------------------------------");
Console.WriteLine("        VÄLKOMMEN TILL BLACKJACK         ");
Console.WriteLine("-----------------------------------------");
Console.ResetColor();

Thread.Sleep(1000);

Console.WriteLine(" hur många ska spela? 1-4 ");
int antalSpelare = int.Parse(Console.ReadLine());

while (antalSpelare < 1 || antalSpelare > 4)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Ogiltigt val. Du måste välja 1, 2, 3 eller 4 spelare.");
    Console.ResetColor();
    Console.Write("Försök igen: ");
    antalSpelare = int.Parse(Console.ReadLine());
}

List<Spelare> spelareLista = new List<Spelare>();

Console.WriteLine();

for (int i = 0; i < antalSpelare; i++)
{
    Console.Write("registera namn för spelare " + (i + 1) + ":");
    string namn = Console.ReadLine();
    Spelare nySpelare = new Spelare(namn);
    spelareLista.Add(nySpelare);
}

Thread.Sleep(2000);
Console.Clear();

while (true) 
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("-----------------------------------------");
    Console.WriteLine("                NY RUNDA                 ");
    Console.WriteLine("-----------------------------------------");
    Console.ResetColor();

for (int i = spelareLista.Count - 1; i >= 0; i--)
    {
        if (spelareLista[i].Plånboken.Ärpank())
        {
            Console.ForegroundColor = ConsoleColor.Red; 
            Console.WriteLine(spelareLista[i].Namn + " är pank och åker ut ");
            Console.ResetColor();
            spelareLista.RemoveAt(i);
        }
    }
   if (spelareLista.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(" Alla är panka, spelet är slut ");
        Console.ResetColor();
        break;
    }
    Console.WriteLine("   DAGS ATT SATSA   ");
    foreach (Spelare s in spelareLista)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(s.Namn + "s tur att satsa ");
        Console.ResetColor();
        s.Plånboken.Frågainsats();
        s.Tömkort(); 
    }

    Delare dator = new Delare();


Thread.Sleep(1000);
Console.WriteLine("   KORTEN DELAS UT   ");

foreach (Spelare s in spelareLista)
    {
        s.DraKort();
        s.DraKort();
    }
    dator.DraKort();
    dator.DraKort();

Thread.Sleep(2000);
Console.WriteLine("Delarens öppna kort " + "["  + dator.kort[0] + "]" + " och ett dolt kort ");

Thread.Sleep(2500);
Console.Clear();

foreach (Spelare s in spelareLista)
    {
        Console.WriteLine("-----------------------------------------");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine( s.Namn + "s tur ");
        Console.ResetColor();
        Console.WriteLine("-----------------------------------------");
        
        while (s.ÄrTjock == false && s.HarStannat == false)
        {
            s.VisaKort(); 
            
            Thread.Sleep(1000);
            Console.WriteLine(" skriv in om du vill [hit] eller [stand]");

            string input = Console.ReadLine().ToLower();

            if (input == "hit")
            {
                s.DraKort(); 
                
                if (s.TotalCards > 21) 
                {
                    s.VisaKort();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Du är tjock!");
                    Console.ResetColor();
                    s.Plånboken.Förlust();
                }
            }
            else if (input == "stand")
            {
                s.HarStannat = true;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" du stannar på " + s.TotalCards + " poäng ");
                Console.ResetColor();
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

Thread.Sleep(1000);
Console.Clear();

    if (nagonKvar == true)
    {
        Console.WriteLine("-----------------------------------------");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("              DEALERNS TUR               ");
        Console.ResetColor();
        Console.WriteLine("-----------------------------------------");
        dator.Spela();
    }

    Thread.Sleep(2000); 
    Console.Clear();
    Console.WriteLine("-----------------------------------------");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("                RESULTAT                 ");
    Console.ResetColor();
    Console.WriteLine("-----------------------------------------");

    Thread.Sleep(2000);
   foreach (Spelare s in spelareLista)
    {
        if (s.ÄrTjock == true)
        {
             Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(s.Namn + " blev tjock ");
            Console.ResetColor();
        }
        else if (dator.totalcards > 21)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(s.Namn + " vann! Dealern blev tjock ");
            Console.ResetColor();
            s.Plånboken.Vinst();
        }
        else if (s.TotalCards > dator.totalcards)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(s.Namn + " vann över dealern");
            Console.ResetColor();
            s.Plånboken.Vinst();
        }
        else if (s.TotalCards < dator.totalcards)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("dealer vinner, " + s.Namn + " förlora");
            Console.ResetColor();
            s.Plånboken.Förlust();
        }
        else if (s.TotalCards == dator.totalcards)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("det blev oavgjort för " + s.Namn);
            Console.ResetColor();
        }
    }

    Thread.Sleep(4000);
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("-----------------------------------------");
    Console.WriteLine("                  KONTO                  ");
    Console.WriteLine("-----------------------------------------");
    Console.ResetColor();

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
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------");
            Console.ResetColor();
            Console.WriteLine(spelareLista[i].Namn + " har tagit ut " + "[" + spelareLista[i].Plånboken.Pengar + "]" + " kr ");
            Console.WriteLine(spelareLista[i].Namn + "s skuld att betala tillbaka är " + "[" + (spelareLista[i].Plånboken.Lånar * 1.67) + "]" + " kr ");
            Console.WriteLine(spelareLista[i].Namn + "s totala vinst blir " + "[" + (spelareLista[i].Plånboken.Pengar - spelareLista[i].Plånboken.Lånar * 1.67) + "]" + " kr");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------");
            Console.ResetColor();
            spelareLista.RemoveAt(i);
        }
    }
    
    if (spelareLista.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Alla spelare har lämnat. Spelet avslutas!");
        Console.ResetColor();
        break; 
        
    }
}


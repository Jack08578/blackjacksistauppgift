

class Plånbok
{
    public int pengar = 100;
    public int insats = 0;

    public void Frågainsats()
    {
        while(true)
        {
        Console.WriteLine(" du har " + pengar + " kr att spela med ");
        Console.WriteLine("hur mycket pengar vill du satsa?");
        insats = int.Parse(Console.ReadLine());

        if(insats > pengar)
        {
            Console.WriteLine(" du är för fattig, ta hand om din ekonomi eller ta ett lån ");
        }
        else if(insats <= 0)
        {
            Console.WriteLine("du få ju inte spela gratis");
        }
        else
        {
            break;
        }

        }
    }
    public void Vinst()
    {
    pengar += insats;
    }
    public void Förlust()
    {
        pengar -= insats;
    }
    public bool Ärpank()
    {
        return pengar <= 0;
    }

}

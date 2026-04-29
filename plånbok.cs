

public class Plånbok
{
    private int pengar = 100;
    private int insats = 0;
    private int lånar;

    public void Frågainsats()
    {
        while(true)
        {
        Console.WriteLine(" du har " + pengar + " kr att spela med ");
        Console.WriteLine("hur mycket pengar vill du satsa?");
        insats = int.Parse(Console.ReadLine());
        
        

        if(insats > pengar)
        {
            Console.WriteLine(" du är för fattig, ta hand om din ekonomi eller ta ett lån, uppfattat ja? eller vill du låna? " );
             string låna = Console.ReadLine();
             if( låna == "låna")
            {
                Console.WriteLine(" hur mycket vill du lägga in");
                lånar = int.Parse(Console.ReadLine());
                if(lånar > 1000000)
                    {
                        Console.WriteLine("du får för mycket skulder");
                    }
                    else
                    {
                        pengar += lånar;
                    }
                
            }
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
    public int Lånar
    {
        set{lånar = value;}
        get{return lånar;}
    } 
    public int Pengar
    {
        set{ pengar = value;}
        get{return pengar;}
    }
    public int Insats
    {
        set{ insats= value;}
        get{return insats;}
    }

}

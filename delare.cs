using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
     
    class Delare
    {
     public List<int> kort = new List<int>();
     public int totalcards = 0;
     public void RaknaPoang()
    {
        totalcards = 0;

        int antalEss = 0;
        foreach( int k in kort)
        {
            totalcards += k;
            if(k == 11)
            {
                antalEss++;
            }
        }
            while( totalcards > 21 && antalEss > 0)
            {
                totalcards -= 10;
                antalEss--;
            }
        
    }
    public void DraKort()
    {
        kort.Add(Kortlek.DraKort());
        RaknaPoang();
    }
    public void Spela()
    { 
        Thread.Sleep(2000); 
        Console.WriteLine("delarens tur");
    
        while (totalcards < 17)
        {
            Console.WriteLine("Delaren drar ett kort");
            DraKort(); 
        }

        
        Console.WriteLine("delarens kort");

        for(int i = 0; i < kort.Count; i++)
        {
           Thread.Sleep(1000); Console.WriteLine(kort[i]);
        }

       Thread.Sleep(1000);
       Console.WriteLine(" delarens slutpoäng " + totalcards);

        if( totalcards > 21)
        {
            Console.WriteLine("datorn är tjock");
        }
    }
    }

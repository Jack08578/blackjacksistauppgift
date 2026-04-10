using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
     
    class delare
    {
     Random delaren =  new Random();
     public List<int> kort = new List<int>();
     public int totalcards = 0;
     public void RaknaPoang()
    {
        totalcards = 0;
        for (int i = 0; i < kort.Count; i++)
        {
            totalcards += kort[i];
        }
    }
    public void DraKort()
    {
        kort.Add(delaren.Next(1, 12));
        RaknaPoang();
    }
    public void Spela()
    {
        Console.WriteLine("delarens tur");
    
        while (totalcards < 17)
        {
            Console.WriteLine("Delaren drar ett kort");
            DraKort(); 
        }
        Console.WriteLine("delarens kort");
        for(int i = 0; i < kort.Count; i++)
        {
            Console.WriteLine(i + " ");
        }
        Console.WriteLine(" delarens slutpoäng " + totalcards);

        if( totalcards > 21)
        {
            Console.WriteLine("du är tjock");
        }
    }
    }

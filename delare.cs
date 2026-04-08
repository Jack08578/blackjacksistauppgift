using System;
using System.Collections.Generic;
using System.Linq;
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
    }

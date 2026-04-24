using System;
using System.Collections.Generic;

public static class Kortlek
{
    public static List<int> Kort = new List<int>();

    public static void Blandany()
    {
        Kort.Clear();

        int[] värden = {2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10, 11};
        
        for(int i = 0; i < 4; i++)
        {
            Kort.AddRange(värden);
        }
    }
    public static int DraKort()
    {
        if(Kort.Count == 0)
        {
            Console.WriteLine("kortleken är slut, blandar en ny");
            Blandany();
        }
        int index = Random.Shared.Next(Kort.Count);
        int dragetkort = Kort[index];
        Kort.RemoveAt(index);

        return dragetkort;
    }
}
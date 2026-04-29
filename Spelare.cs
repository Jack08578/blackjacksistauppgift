using System.Runtime.CompilerServices;
using System.Collections.Generic;

public class Spelare
{
    private string namn;
    private Plånbok plånboken;
    private List<int> kort;
    private int totalCards;
    private bool ärTjock;
    private bool harStannat;
  public Spelare(string namn)
    {
        Namn = namn;
        Plånboken = new Plånbok();
        Kort = new List<int>();
        TotalCards = 0;
        ÄrTjock = false;
        HarStannat = false;
    }
    public string Namn
    {
        get { return namn; }
        set { namn = value; }
    }
    public Plånbok Plånboken
    {
        get { return plånboken; }
        set { plånboken = value; }
    }
    public List<int> Kort
    {
        get { return kort; }
        set { kort = value; }
    }
    public int TotalCards
    {
        get { return totalCards; }
        set { totalCards = value; }
    }

    public bool ÄrTjock
    {
        get { return ärTjock; }
        set { ärTjock = value; }
    }

    public bool HarStannat
    {
        get { return harStannat; }
        set { harStannat = value; }
    }

    public void Tömkort()
    {
        Kort.Clear();
        TotalCards = 0;
        ÄrTjock = false;
        HarStannat = false;
    }
    public void DraKort()
    {
        Kort.Add(Kortlek.DraKort());
        RaknaPoang();
    }
    public void RaknaPoang()
    {
        TotalCards = 0;
        int antalEss = 0;
        
        foreach (int k in Kort)
        {
            TotalCards += k;
            if (k == 11)
            {
                antalEss++;
            }
        }

        while (TotalCards > 21 && antalEss > 0)
        {
            TotalCards -= 10;
            antalEss--;
        }
        if (TotalCards > 21)
        {
            ÄrTjock = true;
        }
    }
    public void VisaKort()
    {
        Console.Write("Namn" + "s " + kort );
        for (int i = 0; i < Kort.Count; i++)
        {
            Console.Write(Kort[i] + " , ");
        }
        Console.WriteLine(" Poäng:" + TotalCards);
    }

}
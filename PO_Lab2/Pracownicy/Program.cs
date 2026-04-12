// See https://aka.ms/new-console-template for more information
Pracownik p1 = new Pracownik("Present", "Andy", 5000);
Pracownik p2 = new Pracownik("Absent", "Kate", 4500);
Pracownik p3 = new Pracownik("Who", "Knwos", 4000);
Kierownik k1 = new Kierownik("Janik", "Adam", 8000);
Dyrektor d1 = new Dyrektor("Kasztan", "Arnold", 10000);
Pracownik.SredniePremie();

class Pracownik
{
    static List<Pracownik> Zaloga = new List<Pracownik>();
    protected string nazwisko;
    protected string imie;
    protected double p_zasadnicza;
    public virtual double Premia()
    {
        Console.WriteLine("Premia pracownik {0}", p_zasadnicza * 0.2d);
        return p_zasadnicza * 0.2d;
    }
    public Pracownik(string nazwisko, string imie, double p_zasadnicza)
    {
        this.nazwisko = nazwisko;
        this.imie = imie;
        this.p_zasadnicza = p_zasadnicza;
        Zaloga.Add(this);
    }
    public static void SredniePremie()
    {
        double sumPremiaP = 0d;
        double sumPremiaS = 0d;
        int ileP = 0;
        int ileS = 0;
        foreach (Pracownik p in Zaloga)
        {
            Type t = p.GetType();
            if (t.Equals(typeof(Pracownik)))
            {
                ileP++;
                sumPremiaP += p.Premia();
            }
            else
            {
                ileS++;
                sumPremiaS += p.Premia();
            }
        }
        if (ileP > 0)
            Console.WriteLine("Średnia premia pracowników: {0}", sumPremiaP / ileP);
        if(ileS > 0)
            Console.WriteLine("Średnia premia szefostwa: {0}", sumPremiaS / ileS);
    }
}
class Kierownik : Pracownik
{
    public override double Premia()
    {
        Console.WriteLine("Premia kierownik {0}", p_zasadnicza * 0.5d);
        return p_zasadnicza * 0.5d;
    }
    public Kierownik(string nazwisko, string imie, double p_zasadnicza) : base(nazwisko, imie, p_zasadnicza) { }
}
class Dyrektor : Pracownik
{
    public override double Premia()
    {
        Console.WriteLine("Premia dyrektor {0}", base.Premia() + 2000d);
        return base.Premia() + 2000d;
    } 
    public Dyrektor(string nazwisko, string imie, double p_zasadnicza) : base(nazwisko, imie, p_zasadnicza) { }
}
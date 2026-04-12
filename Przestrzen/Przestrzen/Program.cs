// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

Console.WriteLine("Hello, World!");
Prosta[] punkty = new Prosta[]
{
    new Prosta(7),
    new Prosta(-3),
    new Plaszczyzna(5,2),
    new Plaszczyzna(-2,9),
    new Przestrzen(4,5,-8),
    new Przestrzen(-3,4,6)
};
double sumaOdleglosc = 0d;
int ileOdleglosc = 0;
foreach (Prosta p in punkty)
{
    p.Odl_zero(true);
    Type t = p.GetType();
    if (t.Equals(typeof(Plaszczyzna)))
    {
        ileOdleglosc++;
        sumaOdleglosc += p.Odl_zero(false);
    }
}
if (ileOdleglosc > 0)
    Console.WriteLine("Średnia odległość punktów na płaszczyźnie od 0 wynosi: {0}",
    sumaOdleglosc / ileOdleglosc);

Przestrzen.Odl_punktow((Przestrzen)punkty[4],
(Przestrzen)punkty[5]);

class Prosta
{
    protected double x;
    public Prosta(double x)
    {
        this.x = x;
    }
    public virtual double Odl_zero(bool wypisz)
    {
        if (wypisz)
            Console.WriteLine("Odległość punktu na prostej do 0: {0}", Math.Abs(x));
        return Math.Abs(x);
    }
}
class Plaszczyzna : Prosta
{
    protected double y;
    public Plaszczyzna(double x, double y) : base(x)
    {
        this.y = y;
    }
    override public double Odl_zero(bool wypisz)
    {
        if (wypisz)
            Console.WriteLine("Odległość punktu na płaszczyźnie do 0: {0}",
            Math.Sqrt(x * x + y * y));
        return Math.Sqrt(x * x + y * y);
    }
}
class Przestrzen : Plaszczyzna
{
    protected double z;
    public Przestrzen(double x, double y, double z) : base(x, y)
    {
        this.z = z;
    }
    override public double Odl_zero(bool wypisz)
    {
        if (wypisz
        )
            Console.WriteLine("Odległość punktu w przestrzeni od 0: {0}",
            Math.Sqrt(x * x + y * y + z * z));
        return Math.Sqrt(x * x + y * y + z * z);
    }
    public static double Odl_punktow(Przestrzen p1, Przestrzen p2)
    {
        Console.WriteLine("Odległość między dwoma punktami w przestrzeni: {0}",
        Math.Sqrt((p2.x - p1.x) * (p2.x - p1.x)
        + (p2.y - p1.y) * (p2.y - p1.y)
        + (p2.z - p1.z) * (p2.z - p1.z)));
        return Math.Sqrt((p2.x - p1.x) * (p2.x - p1.x)
        + (p2.y - p1.y) * (p2.y - p1.y)
        + (p2.z - p1.z) * (p2.z - p1.z));
    }
}

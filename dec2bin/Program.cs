// See https://aka.ms/new-console-template for more information
Console.WriteLine("Program do konwersji liczb dziesiętnych na binarne");
while (true)
{
    int liczba_a;
    Console.Write("Podaj liczbę całkowitą dodatnią lub \"q\" aby wyjść: ");
    string s = Console.ReadLine().ToLower();
    if (s == "q")
        break;
    if (!int.TryParse(s, out liczba_a) || liczba_a < 0)
    {
        Console.WriteLine("Należy podać liczbę całkowitą dodatnią2!!!");
    }
    else
    {
        int liczba_b = liczba_a;
        string s_liczba = "";
        do
        {
            if (liczba_b % 2 == 1)
                s_liczba = "1" + s_liczba;
            else
                s_liczba = "0" + s_liczba;
            liczba_b /= 2;
        }
        while (liczba_b > 0);
        Console.WriteLine($"Postać binarna liczby {liczba_a} to {s_liczba}");
    }
}


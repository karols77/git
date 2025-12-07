// See https://aka.ms/new-console-template for more information
Console.WriteLine("Tabliczka mnożenia");
for (int i = 0; i < 40; i++)
    Console.Write("-");
Console.WriteLine();
for (int y = 1; y <= 10; y++)
{
    for (int x = 1; x <= 10; x++)
    {
        Console.Write($"{x * y,4}");
    }
    Console.WriteLine();
}
for (int i = 0; i < 40; i++)
    Console.Write("-");
Console.WriteLine();
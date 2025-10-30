Console.WriteLine("Введите количество");
int a = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= a; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("6");
    }
    Console.WriteLine();
}
Console.WriteLine("Введите количество");
int b = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= b; i++)
{
    for (int j = i; j <= b; j++)
    {
        Console.Write("5");
    }
    Console.WriteLine();
}
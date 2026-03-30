Console.Write("Digite um valor : ");
bool valueA = bool.Parse(Console.ReadLine());

Console.Write("Digite um outro valor : ");
bool valueB = bool.Parse(Console.ReadLine());

if (valueA == valueB)
{
    if (valueA)
        Console.WriteLine("Ambos são verdadeiros");
    else
        Console.WriteLine("Ambos são falsos");
}
else
{
    Console.WriteLine("Um é verdadeiro e o outro é falso");
}
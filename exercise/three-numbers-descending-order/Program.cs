Console.WriteLine("Digite o primeiro valor: ");
int value01 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo valor: ");
int value02 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o terceiro valor: ");
int value03 = int.Parse(Console.ReadLine());

int [] numeros = { value01, value02, value03 };

Array.Sort(numeros);
Array.Reverse(numeros);


Console.WriteLine("Array NUMEROS: ");

foreach (var item in numeros)
{
    Console.WriteLine(item);
}

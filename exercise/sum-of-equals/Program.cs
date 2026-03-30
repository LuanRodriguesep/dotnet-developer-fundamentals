Console.WriteLine("Digite um valor: ");

int value = int.Parse(Console.ReadLine());

int before = value - 1;
int after = value + 1;

Console.Write($"{before}, {value} e {after}");
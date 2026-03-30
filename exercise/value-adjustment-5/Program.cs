Console.WriteLine("Digite um valor para adicionarmos o acresimo: ");

double value = double.Parse(Console.ReadLine());

double operation = (value * 5) / 100;

double result = value + operation;

Console.WriteLine($"Após o acrescimo de 5% o seu valor aumentou para {result}");
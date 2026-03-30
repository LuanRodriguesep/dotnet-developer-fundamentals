Console.WriteLine("Digite seu salario (1293,20): ");
double mySalary = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do salário minimo (1293,20): ");
double minSalary = double.Parse(Console.ReadLine());

double manySalaries = mySalary / minSalary;

Console.WriteLine($"Você ganha {Math.Floor(manySalaries)} salario minimo");

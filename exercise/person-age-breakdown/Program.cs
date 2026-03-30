/*

15 - Faça um algoritmo que leia o ano em que uma pessoa nasceu, imprima na tela quantos anos, meses e dias essa pessoa ja viveu. Leve em
consideração o ano com 365 dias e o mês com 30 dias.
(Ex: 5 anos, 2 meses e 15 dias de vida)

*/


Console.WriteLine("--- CONTADOR DE VIDA ---");

Console.WriteLine("Digite o dia que você nasceu: ");
int birthdate = int.Parse(Console.ReadLine()); 

Console.WriteLine("Digite o dia que você nasceu: ");
int birthmonth = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o dia que você nasceu: ");
int birthyear = int.Parse(Console.ReadLine());

Console.WriteLine("Digite um dia para calcularmos: ");
int date = int.Parse(Console.ReadLine()); 

Console.WriteLine("Digite o mes para calcularmos: ");
int month = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o ano para calcularmos: ");
int years = int.Parse(Console.ReadLine());


birthyear = years - birthyear;

if (month < birthmonth)
{
    birthyear -= 1;
} else if (birthmonth == month && date < birthdate)
{
    birthyear -= 1;
}

birthmonth = month - birthmonth;

if (birthmonth < 0)
{
    birthmonth += 12; 
}

birthdate = date - birthdate;

if (birthdate < 0)
{
    birthdate += 30;
}

Console.WriteLine($"Você tem {birthyear} de vida e {birthmonth} meses e {birthdate} dias");
// 2 - Faça um algoritmo para receber um número qualquer e imprimir na tela se o número é par ou ímpar, positivo ou negativo.

Console.WriteLine("Digite um valor para verificarmos se é par ou impar: ... ... ...");
int value = int.Parse(Console.ReadLine());

if (value % 2 == 0 && value > 0 )
{
    Console.WriteLine("Esse numero é PAR e POSITIVO");
} else if (value % 2 != 0 && value > 0 )
{
    Console.WriteLine("Esse numero é IMPAR e POSITIVO");
} else if (value % 2 == 0 && value < 0 )
{
    Console.WriteLine("Esse numero é PAR e NEGAATIVO");
} else if ( value % 2 != 0 && value < 0)
{
    Console.WriteLine("Esse numero é IMPAR e NEGATIVO");
} else if (value == 0 )
{
    Console.Write("Esse numero provavelmente é o zero, ele é neutro");
}
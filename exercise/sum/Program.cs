// 1 - Faça um algoritmo que leia os valores de A, B, C e em seguida imprima na tela
// a soma entre A e B é mostre se a soma é menor que C.

// https://www.dio.me/articles/lista-de-exercicios-para-treinar-logica-de-programacao



Console.Write("Digite o valor A:");
int valueA = int.Parse(Console.ReadLine());

Console.Write("Digite o valor de B:");
int valueB =  int.Parse(Console.ReadLine());

Console.Write("Digite o valor de C:");
int valueC = int.Parse(Console.ReadLine());

int valueAeB = valueA + valueB;

if (valueAeB > valueC)
{
    Console.Write("A soma do A com B é maior que e o valor de C");
} if (valueAeB == valueC)
{
    Console.Write("O valor de A com B é igual o valor de C");
} if (valueAeB < valueC)
{
    Console.Write("Valor de A com B é menor que valor de C");
}
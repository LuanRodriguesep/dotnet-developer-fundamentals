/*

14 - Faça um algoritmo que receba um valor A e B, 
e troque o valor de A por B e o valor de B por A e imprima na tela os valores.

*/

Console.WriteLine("Digite o valor de A :");
int ValueA = int.Parse(Console.ReadLine());


Console.WriteLine("Digite o valor de B: ");
int ValueB = int.Parse(Console.ReadLine());

int values = ValueA;

ValueA = ValueB;

ValueB = values;

Console.WriteLine($" A = {ValueA} ---- B = {ValueB}");
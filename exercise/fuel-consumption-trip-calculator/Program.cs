/*

22 - Faça um algoritmo que calcule a quantidade de litros de combustível gastos em uma viagem, 
sabendo que o carro faz 12km com um litro.
Deve-se fornecer ao usuário o tempo que será gasto na viagem a sua velocidade média, distância percorrida e a quantidade de litros utilizados para fazer a viagem.

Fórmula: distância = tempo x velocidade.

litros usados = distância / 12.

*/

Console.WriteLine("Digite o tempo que será gasto em horas ex.. (5) : ");
double time = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a velocidade média em km/h: ");
double kmHours = double.Parse(Console.ReadLine());

double distance = Math.Round(time * kmHours, 2);

double fuel = Math.Round(distance / 12, 2);

Console.WriteLine($"A distância percorrida é {distance}km, e o consumo será de {fuel} litros de combustível");
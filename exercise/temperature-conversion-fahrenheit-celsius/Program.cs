/*

17 - Faça um algoritmo que leia uma 
temperatura em Fahrenheit e calcule a temperatura correspondente em grau Celsius.
Imprima na tela as duas temperaturas. Fórmula: C = (5 * ( F-32) / 9)

*/

Console.WriteLine("Digite a temperatura em Fahreneit: ");
double fahreneit = double.Parse(Console.ReadLine());

double celsius = (5 * (fahreneit - 32) / 9);

Console.WriteLine($"A temperatura {fahreneit} convertida de Fahreneit para Celsius é de {Math.Round(celsius,2)}");
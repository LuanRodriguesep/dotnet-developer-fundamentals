/*

9 - Faça um algoritmo que calcule o IMC (Índice de Massa Corporal) de uma pessoa, leia o seu peso e sua altura e imprima na tela sua condição 

de acordo com a tabela abaixo:

Fórmula do IMC = peso / (altura) ²

Tabela Condições IMC

  

 Abaixo de 18,5   | Abaixo do peso          

 Entre 18,6 e 24,9 | Peso ideal (parabéns)  

 Entre 25,0 e 29,9 | Levemente acima do peso

 Entre 30,0 e 34,9 | Obesidade grau I 

 Entre 35,0 e 39,9 | Obesidade grau II (severa)

 Maior ou igual a 40 | Obesidade grau III (mórbida)

*/

Console.Write("Digite sua peso em kg (74) : ");
double weight = double.Parse(Console.ReadLine());

Console.Write("Digite sua altura em metros (1,74) : ");
double height = double.Parse(Console.ReadLine());

double imc = weight / (height * height);

Console.WriteLine(Math.Round(imc, 1));

if (imc < 18.5)
{
    Console.WriteLine("Abaixo do peso");
} else if (imc >= 18.5 && imc < 24.9)
{
    Console.WriteLine("Peso ideal (Parabéns)");
} else if (imc >= 25.0 && imc < 29.9)
{
    Console.WriteLine("Levemente acima do peso");
} else if (imc >= 30.0 && imc < 34.9)
{
    Console.WriteLine("Obesidade grau I");
} else if (imc >= 35.0 && imc < 39.9)
{
    Console.WriteLine("Obesidade grau II (severa)");
} else if (imc >= 40.0)
{
    Console.WriteLine("Obesidade grau III (morbida)");
} else
{
    Console.WriteLine("Não conseguimos processar esses valores, revise e tente novamente.");
}
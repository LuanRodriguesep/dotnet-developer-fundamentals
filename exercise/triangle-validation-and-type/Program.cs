/*

16 - Faça um algoritmo que leia três valores que representam os três lados de um triângulo 
e verifique se são válidos, determine se o triângulo é 

*/

Console.WriteLine("Digite o lado A : ");
int A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o lado B : ");
int B = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o lado C : ");
int C = int.Parse(Console.ReadLine());


if (A + B > C && A + C > B && B + C > A)
{
    Console.WriteLine("Triangulo Válido");
} else
{
    Console.WriteLine("Triangulo Inválido");
    return;
}

Console.WriteLine("                      ");
Console.WriteLine("                      ");

if (A != B && A != C && B != C)
{
    Console.WriteLine("Triangulo Escaleno");
} else if (A == B && A != C)
{
    Console.WriteLine("Triangulo Isosceles");
} else
{
    Console.WriteLine("Triangulo Equilátero");
}
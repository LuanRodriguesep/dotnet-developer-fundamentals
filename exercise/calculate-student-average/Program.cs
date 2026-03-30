/*
 11 - Faça um algoritmo que leia quatro notas obtidas por um aluno, 
 calcule a média das nota obtidas, imprima na tela o nome do aluno e 
 se o aluno foi aprovado ou reprovado. 
 Para o aluno ser considerado aprovado sua média final deve ser maior ou igual a 7.
*/

Console.WriteLine("Digite o nome do aluno: ");
string nameStudent = Console.ReadLine();

Console.WriteLine("Digite a primeira nota: ");
double valueA = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota: ");
double valueB = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota: ");
double valueC = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a quarta nota: ");
double valueD = double.Parse(Console.ReadLine());

double average = (valueA + valueB + valueC + valueD) / 4;

if (average > 10 || average < 0 )
{
    Console.WriteLine("Revise os valores informados e tente novamente.");
    return;
}

else if (average >= 7)
{
    Console.WriteLine($"Aluno: {nameStudent} --- Média: {Math.Round(average, 2)} ---- Status: APROVADO");
} else
{
    Console.WriteLine($"Aluno: {nameStudent} --- Média: {Math.Round(average, 2)} ---- Status: REPROVADO");
}
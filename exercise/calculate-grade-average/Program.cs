/*

 10 - Faça um algoritmo que leia três notas obtidas por um aluno, 
 e imprima na tela a média das notas.

*/

Console.WriteLine("Digite a primeira nota : ");
double value01 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota : ");
double value02 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota : ");
double value03 = double.Parse(Console.ReadLine());

double [] notes = {value01, value02, value03};

double sumNotes = 0;

foreach (double item in notes)
{
    sumNotes += item;

}
 double average = sumNotes / notes.Length;

Console.WriteLine($"A media do aluno é : {Math.Round(average, 2)}");
/*

 13 - Faça algoritmo que leia o nome e a idade de uma peso e
  imprima na tela o nome da pessoa e se ela é maior ou menor de idade. 

*/

Console.WriteLine("Digite seu nome: ");
string name = Console.ReadLine();

Console.WriteLine("Digite sua idade: ");
int age = int.Parse(Console.ReadLine());

if (age >= 18 )
{
    Console.WriteLine($"Nome: {name} --- idade: {age} --- status: Maior de idade");

}else if(age > 0 && age < 18)
{
    Console.WriteLine($"Nome: {name} --- idade: {age} --- status: Menor de idade");
} else
{
    Console.WriteLine($"Idade inválida");
}
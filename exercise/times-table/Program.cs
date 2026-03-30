/*

19 - Faça um algoritmo que imprima na tela a tabuada de 1 até 10.

*/

Console.WriteLine("Digite o numero que voce gostaria de ver a tabuada  : ");
int number = int.Parse(Console.ReadLine());


Console.WriteLine("Digite ate que numero voce gostaria de ver a tabuada : ");
int valueTwo = int.Parse(Console.ReadLine());



for (int i = 0 ; i <= valueTwo ; i ++ )
{
    int result = number * i ;

    Console.WriteLine($"{number} x {i} = {result}");
}
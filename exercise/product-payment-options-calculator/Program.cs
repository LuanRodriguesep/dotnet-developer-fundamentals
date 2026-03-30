/*
 12 - Faça um algoritmo que leia o valor de um produto e determine o valor que deve ser pago, conforme a escolha da forma de pagamento

 pelo comprador e imprima na tela o valor final do produto a ser pago. Utilize os códigos da tabela de condições de pagamento para efetuar o cálculo adequado.

 

 Tabela de Código de Condições de Pagamento

 

 1 - À Vista em Dinheiro ou Pix, recebe 15% de desconto

 2 - À Vista no cartão de crédito, recebe 10% de desconto

 3 - Parcelado no cartão em duas vezes, preço normal do produto sem juros

 4 - Parcelado no cartão em três vezes ou mais, preço normal do produto mais juros de 10%
*/

double valueNotebook = 5500.00;
double valueTeclado = 2300.00;
double valueMouse = 500.00;
double valueMonitor = 2000.00;
double shoppingCart = 0;


Console.WriteLine("--- Loja do CSHARP ---");
Console.WriteLine("---                ---");
Console.WriteLine("--- --          -- ---");
Console.WriteLine("---------   ---------");
Console.WriteLine("                      ");

string[] products = { " 01 - NOTEBOOK", " 02 - TECLADO", " 03 - MOUSE", " 04 - MONITOR", " 05 - SAIR" };

foreach (var item in products)
{
    Console.WriteLine(item);
}

Console.WriteLine("Digite o numero equivalente ao item desejado --- --- (ex: 4)");

int numberProduct = int.Parse(Console.ReadLine());

if (numberProduct == 1)
{
    shoppingCart = valueNotebook;
} else if (numberProduct == 2)
{
    shoppingCart = valueTeclado;
} else if (numberProduct == 3)
{
    shoppingCart = valueMouse;
} else if (numberProduct == 4)
{
    shoppingCart = valueMonitor;
} else if (numberProduct == 5)
{
    return;
} else if (numberProduct  > 5 || numberProduct < 1)
{
    Console.WriteLine("Opção inválida! Tente novamente.");
    return;
}

// Console.WriteLine($"Valor do carrinho ----------- > {shoppingCart}");

Console.WriteLine($" Selecione a forma de pagamento: --- --- (ex: 3) ");
Console.WriteLine("                                                  ");

Console.WriteLine($" 1 - À Vista em Dinheiro ou Pix, recebe 15% de desconto ");
Console.WriteLine($" 2 - À Vista no cartão de crédito, recebe 10% de desconto ");
Console.WriteLine($" 3 - Parcelado no cartão em duas vezes, preço normal do produto sem juros ");
Console.WriteLine($" 4 - Parcelado no cartão em três vezes ou mais, preço normal do produto mais juros de 10% ");

int paymentMethod = int.Parse(Console.ReadLine());

if (paymentMethod == 1)
{
    shoppingCart -= ((shoppingCart * 15) / 100);
} else if (paymentMethod == 2 )
{
    shoppingCart -= ((shoppingCart * 10) / 100);
} else if (paymentMethod == 4)
{
    shoppingCart += ((shoppingCart * 10) / 100);
} else if (paymentMethod < 1 || paymentMethod > 4)
{
    Console.WriteLine("Forma de pagamento invalida");
    return;
}

Console.WriteLine($"Sua compra deu um total de R$ {shoppingCart}, volte sempre, OBRIGADO!");

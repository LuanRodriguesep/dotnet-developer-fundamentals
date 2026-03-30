int[] myNumbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];



foreach (var item in myNumbers)
{
    foreach (var position in myNumbers)
    {

        int result = item * position;
        Console.WriteLine($" {item}  x {position} = {result}");
        Console.WriteLine($"                                ");

    }

}
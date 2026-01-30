using System;
class Max
{
    static void Main()
    {
        int sum = 0, subtract = 0;
        int maxx = max(23, 34, 12, out sum, out subtract);
        Console.WriteLine("sum = " + sum);
        Console.WriteLine("subtract = " + subtract);
        Console.WriteLine("max number = " + maxx);
    }
    static int max(int a, int b, int c, out int sum, out int subtract)
    {
        sum = a + b + c;
        subtract = a - b - c;
        int maxx = a;
        if (b > maxx && b > c)

            Console.WriteLine(b + "is the greatest...");

        else if (c > maxx && c > b)

            Console.WriteLine(c + "is the greatest...");
        else
            Console.WriteLine(maxx + "is the greatest");
        return maxx;


    }
}

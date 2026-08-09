using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();

        string a = input[0];
        string b = input[1];
        string c = input[2];

        string max = a;

        if (IsGreater(b, max))
            max = b;
        if (IsGreater(c, max))
            max = c;

        Console.WriteLine(max);
    }

    static bool IsGreater(string x, string y)
    {
        if (x.Length != y.Length)
            return x.Length > y.Length;
        return string.Compare(x, y) > 0;
    }
}
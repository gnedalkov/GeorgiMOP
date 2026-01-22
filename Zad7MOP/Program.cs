static int Factorial(int n)
{
    int result = 1;
    for (int i = 1; i <= n; i++)
        result *= i;
    return result;
}

static void Main()
{
    Console.Write("n = ");
    int n = int.Parse(Console.ReadLine());
    Console.Write("k = ");
    int k = int.Parse(Console.ReadLine());

    int permutations = Factorial(n);
    int combinations = Factorial(n) / (Factorial(k) * Factorial(n - k));
    int variations = Factorial(n) / Factorial(n - k);

    Console.WriteLine("Permutations: " + permutations);
    Console.WriteLine("Combinations: " + combinations);
    Console.WriteLine("Variations: " + variations);
}
Console.Write("Enter number of vectors: ");
int n = int.Parse(Console.ReadLine());

double shortestLength = double.MaxValue;
double sx = 0, sy = 0, sz = 0;

for (int i = 0; i < n; i++)
{
    Console.Write("Enter vector x y z: ");
    string[] parts = Console.ReadLine().Split(' ');
    double x = double.Parse(parts[0]);
    double y = double.Parse(parts[1]);
    double z = double.Parse(parts[2]);

    double length = Math.Sqrt(x * x + y * y + z * z);

    if (length < shortestLength)
    {
        shortestLength = length;
        sx = x;
        sy = y;
        sz = z;
    }
}

Console.WriteLine($"Shortest vector: ({sx}, {sy}, {sz})");
Console.WriteLine("Length: " + shortestLength);
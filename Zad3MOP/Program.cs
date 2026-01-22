Console.WriteLine("Enter the matrix values:");

double a = double.Parse(Console.ReadLine());
double b = double.Parse(Console.ReadLine());
double c = double.Parse(Console.ReadLine());

double d = double.Parse(Console.ReadLine());
double e = double.Parse(Console.ReadLine());
double f = double.Parse(Console.ReadLine());

double g = double.Parse(Console.ReadLine());
double h = double.Parse(Console.ReadLine());
double i = double.Parse(Console.ReadLine());

double det =
    a * (e * i - f * h)
  - b * (d * i - f * g)
  + c * (d * h - e * g);

Console.WriteLine("Determinant: " + det);
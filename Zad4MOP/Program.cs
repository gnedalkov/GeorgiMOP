Console.WriteLine("Enter coefficients a, b, c of ax^2 + bx + c = 0");

double a = double.Parse(Console.ReadLine());
double b = double.Parse(Console.ReadLine());
double c = double.Parse(Console.ReadLine());

double discriminant = b * b - 4 * a * c;

if (discriminant < 0)
{
    Console.WriteLine("No real roots.");
}
else
{
    double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
    double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);

    Console.WriteLine("Root 1: " + x1);
    Console.WriteLine("Root 2: " + x2);
}
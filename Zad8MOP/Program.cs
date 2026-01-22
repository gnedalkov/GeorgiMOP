int throwsCount = 100000;
int[] faceCount = new int[6];
Random random = new Random();

for (int i = 0; i < throwsCount; i++)
{
    int dice = random.Next(1, 7);
    faceCount[dice - 1]++;
}

for (int i = 0; i < 6; i++)
{
    double probability = (double)faceCount[i] / throwsCount;
    Console.WriteLine("Face " + (i + 1) + ": " + probability);
}
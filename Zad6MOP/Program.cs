using System.Linq;

Console.WriteLine("Enter set A:");
string[] input1 = Console.ReadLine().Split(' ');
double[] nums1 = new double[input1.Length];
for (int i = 0; i < input1.Length; i++)
    nums1[i] = double.Parse(input1[i]);

Console.WriteLine("Enter set B:");
string[] input2 = Console.ReadLine().Split(' ');
double[] nums2 = new double[input2.Length];
for (int i = 0; i < input2.Length; i++)
    nums2[i] = double.Parse(input2[i]);

var intersection = nums1.Intersect(nums2);
var union = nums1.Union(nums2);
var difference = nums1.Except(nums2);

Console.WriteLine("Intersection: " + string.Join(" ", intersection));
Console.WriteLine("Union: " + string.Join(" ", union));
Console.WriteLine("Difference (A-B): " + string.Join(" ", difference));
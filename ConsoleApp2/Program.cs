using System.Security.Cryptography;

internal class Program
{
    private static void Main(string[] args)
    {
        #region 1ci
        //Verilmish ededin mertebelerinin en boyuyunu tapan alqoritm Misal: input 7481, output 8
        //int a = -839563;
        //int k = 0;
        //int max = 0;
        //if (a < 0) a = 0 - a;
        //while (a > 0)
        //{
        //    k = a % 10;
        //    if (k > max) max = k;
        //    a /= 10;

        //}
        //Console.WriteLine(max);
        #endregion

        #region 2ci
        //Verilmish ededin 2 quvveti olub olmadigini tapan alqoritm Misal: input 8 output 2-in quvvetidir ve ya input 9 2-in quvveti deyil
        //int n = 16;
        //int p = 1;
        //while (p<n)
        //{
        //    p *= 2;

        //}      
        //if(n>0)
        //{
        //    if (p == n) Console.WriteLine($"{n} 2-nin quvvetidir");
        //    else Console.WriteLine($"{n} 2-nin quvveti deyil");
        //}
        //else Console.WriteLine("Musbet eded daxil edin");
        #endregion

        #region 3cu
        //Verilmish arrayda en kicik ve en boyuk ededlerin cemini cixaran alogirthm
        //float[] numbers = {2,4,52,5,6,73,45,8};
        //if (numbers.Length == 0)
        //{
        //    Console.WriteLine("Array is empty");
        //    return;
        //}

        //float min = numbers[0];
        //float max = numbers[0];
        //foreach (var num in numbers)
        //{
        //    if (num<min) min = num;
        //    if (num>max) max = num;
        //}
        //Console.WriteLine($"Cem={min+max}");
        #endregion

        #region 4cu
        //Verilmish arrayda hem tek eded olan hemde 3 - e bolunen ededlerin sayini cixaran algorithm
        //float[] numbers = {4,3,6,21,35,18, 54,452,99};
        //int count = 0;
        //if (numbers.Length == 0) 
        //{
        //    Console.WriteLine("Array is empty");
        //    return;
        //}
        //foreach (var num in numbers)
        //{
        //    if (num % 2 != 0 && num % 3 == 0) count++;
        //}
        //Console.WriteLine($"Count={count}");
        #endregion

        #region 5ci
        //Verilmish arrayda murekkeb ededlerin sayini cixaran algorithm misal:input { 5,9,12,11} output 2
        //int[] array = { 2, 18, 13, 21, 5, 43, 20 };
        //int count2 = 0;
        //if (array.Length == 0)
        //{
        //    Console.WriteLine("Array is empty");
        //    return;
        //}
        //foreach (var num in array)
        //{
        //    int count1 = 0;

        //    for (int i = 1; i <= num; i++)
        //    {
        //        if (num % i == 0) count1++;
        //    }
        //    if (count1 > 2) count2++;
        //}
        //Console.WriteLine("Murekkeb ededlerin sayi:" + count2);

        #endregion
    }
}

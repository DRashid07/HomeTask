//using System;

//class Program
//{
//    static void Main()
//    {
//        double a, b, c;


//        a = double.Parse(Console.ReadLine());
//        b = double.Parse(Console.ReadLine());
//        c = double.Parse(Console.ReadLine());


//        if (a + b > c && a + c > b && b + c > a)
//        {

//            if (a * a + b * b == c * c ||
//                a * a + c * c == b * b ||
//                b * b + c * c == a * a)
//            {
//                Console.WriteLine("Düzbucaqlı üçbucaqdır.");
//            }
//            else
//            {
//                Console.WriteLine("Düzbucaqlı üçbucaq deyil.");
//            }
//        }
//        else
//        {
//            Console.WriteLine("Bu tərəflərlə üçbucaq qurmaq mümkün deyil.");
//        }
//    }
//}




//string text = Console.ReadLine();
//int len = text.Length;

//if (len == 0)
//{
//    Console.WriteLine("Mətn boşdur.");
//}
//else if (len % 2 == 1)
//{
//    int mid = len / 2;
//    Console.WriteLine("Ortadakı simvol: " + text[mid]);
//}
//else
//{
//    int mid1 = len / 2 - 1;
//    int mid2 = len / 2;
//    Console.WriteLine("Ortadakı simvollar: " + text[mid1] + text[mid2]);
//}



//int n = 753284;
//int sum = 0;

//        while (n != 0)
//        {
//            int digit = Math.Abs(n % 10);
//            if (digit == 2 || digit == 3 || digit == 5 || digit == 7)
//            {
//                sum += digit;
//            }
//            n /= 10;
//        }

//        Console.WriteLine("Sade reqemlerin cemi: " + sum);



//int x = 6;
//int y = 15;
//int max = 0;
//for (int i = 1; i < x; i++)
//{
//    if (y % i == 0)
//    {
//        max = i;
//    }
//}
//Console.WriteLine(max);
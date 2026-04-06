using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExecuteAllProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== All Projects Name =====");
                Console.WriteLine("1. Even/Odd");
                Console.WriteLine("2. Prime or Not");
                Console.WriteLine("3. Reverse Number");
                Console.WriteLine("4. Factorial");
                Console.WriteLine("5. Fibonacci");
                Console.WriteLine("6. Array Sum");
                Console.WriteLine("7. Max in Array");
                Console.WriteLine("8. Reverse Array");
                Console.WriteLine("9. Sum of Digits in Array");
                Console.WriteLine("10. Reverse String");
                Console.WriteLine("11. Sum of Digits");
                Console.WriteLine("12. Count Vowels");
                Console.WriteLine("0. Exit");

                int choise = CheckInteger("Enter a Number you want to Choose : ");
                //Console.Write("Enter a Number you want to Choose : ");
                //int choise = Convert.ToInt32(Console.ReadLine());
                switch (choise)
                {
                    case 1: EvenOdd(); break;
                    case 2: Prime(); break;
                    case 3: Reverce(); break;
                    case 4: Factorial(); break;
                    case 5: Fibonacci(); break;
                    case 6: SumOfArray(); break;
                    case 7: MaxNum(); break;
                    case 8: ReverceArray(); break;
                    case 9: TwoNum(); break;
                    case 10: ReverceString(); break;
                    case 11: SumOfNumbers(); break;
                    case 12: CountVowels(); break;
                    default: Console.WriteLine("Invalid number you have chosen"); break;
                }
            }

            //void ShowAllPrograms()
            //{
            //    Console.WriteLine("\n===== All Projects Name =====");
            //    Console.WriteLine("1. Even/Odd");
            //    Console.WriteLine("2. Prime or Not");
            //    Console.WriteLine("3. Reverse Number");
            //    Console.WriteLine("4. Factorial");
            //    Console.WriteLine("5. Fibonacci");
            //    Console.WriteLine("6. Array Sum");
            //    Console.WriteLine("7. Max in Array");
            //    Console.WriteLine("8. Reverse Array");
            //    Console.WriteLine("9. Two Sum");
            //    Console.WriteLine("10. Reverse String");
            //    Console.WriteLine("11. Sum of Digits");
            //    Console.WriteLine("12. Count Vowels");
            //    Console.WriteLine("0. Exit");

            //    Console.Write("Enter a Number Between 1 to 12 you want to Choose : ");
            //    int choise = Convert.ToInt32(Console.ReadLine());
            //    switch (choise)
            //    {
            //        case 1: EvenOdd(); break;
            //        case 2: Prime(); break;
            //        case 3: Reverce(); break;
            //        case 4: Factorial(); break;
            //        case 5: Fibonacci(); break;
            //        case 6: SumOfArray(); break;
            //        case 7: MaxNum(); break;
            //        case 8: ReverceArray(); break;
            //        case 9: TwoNum(); break;
            //        case 10: ReverceString(); break;
            //        case 11: SumOfNumbers(); break;
            //        case 12: CountVowels(); break;
            //        default: Console.WriteLine("Invalid number you have chosen"); break;
            //    }
            //    ShowAllPrograms();
            //}
            //ShowAllPrograms();
        }

        //1. Check Even Or Odd Number
        static void EvenOdd()
        {
            int num = CheckInteger("Enter a Numnber to Find Even Or Odd: ");

            //Console.Write("Enter a Numnber to Find Even Or Odd: ");
            //int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine(num + " is Even Number. ");
            }
            else
            {
                Console.WriteLine(num + " is Odd Number ");
            }
        }


        //2. Check Number is Prime or Not
        static void Prime()
        {
            int pnum = CheckInteger("Enter a Number to check Prime or Not: ");
            //Console.Write("Enter a Number to check Prime or Not: ");
            //int pnum = Convert.ToInt32(Console.ReadLine());
            bool isPrime = true;

            for (int i = 2; i <= pnum / 2; i++)
            {
                if (pnum % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (pnum > 1 && isPrime)
                Console.WriteLine(pnum + " is Prime Number.");
            else
                Console.WriteLine(pnum + " is Not a Prime Number.");

        }

        //3. Reverce a Number 
        static void Reverce()
        {
            int rnum = CheckInteger("Enter a Number to Reverce : ");

            //Console.Write("Enter a Number to Reverce : ");
            //int rnum = Convert.ToInt32(Console.ReadLine());

            int reverce = 0;
            while (rnum != 0)
            {
                int digit = rnum % 10;
                reverce = reverce * 10 + digit;
                rnum = rnum / 10;
            }
            Console.WriteLine("The Reverce Number is : " + reverce);
        }

        //4. Factorial Number
        static void Factorial()
        {
            int fnum = CheckInteger("Enter a Number to Print Factorial: ");
            //Console.Write("Enter a Number to Print Factorial: ");
            //int fnum = Convert.ToInt32(Console.ReadLine());

            int fact = 1;
            for (int i = 1; i <= fnum; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine($"The Number {fnum} of Factorial is : " + fact);
        }


        //5. Fibonacci Series
        static void Fibonacci()
        {
            int fibnum = CheckInteger("Enter a Number to print Fibonacci Series : ");
            //Console.Write("Enter a Number to print Fibonacci Series : ");
            //int fibnum = Convert.ToInt32(Console.ReadLine());
            int first = 0;
            int second = 1;
            int next;
            Console.Write("The Fibonacci Series is : ");
            Console.Write(first + " " + second + " ");
            for (int i = 2; i < fibnum; i++)
            {
                next = first + second;

                Console.Write(" " + next + " ");
                first = second;
                second = next;
            }
            Console.WriteLine();
        }

        //6.  Sum of The Array

        static void SumOfArray()
        {
            //Console.Write("Enter the Size of Array : ");
            //int size = Convert.ToInt32(Console.ReadLine());
            int size = CheckInteger("Enter the Size of Array : ");
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                //Console.Write($"Enter {i + 1} Number in Array : ");
                //arr[i] = Convert.ToInt32(Console.ReadLine());
                arr[i] = CheckInteger($"Enter {i + 1} Number in Array : ");
            }

            int sum = 0;
            foreach (var item in arr)
            {
                sum = sum + item;
            }
            Console.WriteLine($"The Sum of Array is : " + sum);
        }

        //7.  Maximum Number in Array 
        static void MaxNum()
        {
            //Console.Write("Enter the Size of Array : ");
            //int size = Convert.ToInt32(Console.ReadLine());
            int size = CheckInteger("Enter the Size of Array : ");
            int[] arr1 = new int[size];
            for (int i = 0; i < size; i++)
            {
                //Console.Write($"Enter {i + 1} Element in Array : ");
                //arr1[i] = Convert.ToInt32(Console.ReadLine());
                arr1[i] = CheckInteger($"Enter {i + 1} Element in Array : ");

            }
            int max = arr1[0];
            foreach (var item in arr1)
            {
                if (item > max)
                {
                    max = item;
                }
            }
            Console.WriteLine("The Maximum Number of Array is : " + max);
        }

        //8. Reverce in Array 
        static void ReverceArray()
        {
            //Console.WriteLine("Enter the Size of Array : ");
            //int size = Convert.ToInt32(Console.ReadLine());
            int size = CheckInteger("Enter the Size of Array : ");
            int[] arr2 = new int[size];
            for (int i = 0; i < arr2.Length; i++)
            {
                //Console.Write($"Enter the {i + 1} Element in Array : ");
                //arr2[i] = Convert.ToInt32(Console.ReadLine());
                arr2[i] = CheckInteger($"Enter the {i + 1} Element in Array : ");
            }
            Console.WriteLine("The Reverce of Array is : ");

            for (int i = arr2.Length - 1; i >= 0; i--)
            {
                Console.Write(arr2[i] + " ");
            }
        }

        //9. Find Two Numbers which the sum of given Number
        static void TwoNum()
        {
            //Console.Write("Enter the Size of Array : ");
            //int size = Convert.ToInt32(Console.ReadLine());
            int size = CheckInteger("Enter the Size of Array : ");
            int[] arr3 = new int[size];
            for (int i = 0; i < arr3.Length; i++)
            {
                //Console.Write($"Enter the {i + 1} Element in Array :");
                //arr3[i] = Convert.ToInt32(Console.ReadLine());
                arr3[i] = CheckInteger($"Enter the {i + 1} Element in Array :");
            }
            //Console.Write("Enter The Number to Find : ");
            //int targate = Convert.ToInt32(Console.ReadLine());
            int target = CheckInteger("Enter the number to find the sum of its digits: ");
            bool found = false;
            for (int i = 0; i < arr3.Length; i++)
            {
                for (int j = 1; j < arr3.Length; j++)
                {
                    if (arr3[i] + arr3[j] == target)
                    {
                        Console.WriteLine(arr3[i] + " + " + arr3[j] + " = " + target);
                        found = true;
                    }

                }
            }
            if (!found)
            {
                Console.WriteLine("Number is Not Available in Array!");
            }
        }


        //10. Reverce a Straing 
        static void ReverceString()
        {
            //Console.Write("Enter a String : ");
            //string str = Console.ReadLine();  // " Nikhil Vishwakarma"
            string str = CheckString("Enter a String : ");
            string reverce = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                reverce = reverce + str[i];
            }
            Console.WriteLine("The Reverce String is : " + reverce);

        }



        //11. find sum of digits of a number
        static void SumOfNumbers()
        {
            int snum = CheckInteger("Enter Numbers You Want to Sum : ");


            int sum = 0;
            while (snum != 0)
            {
                sum = sum + snum % 10;
                snum = snum / 10;
            }
            Console.WriteLine("The Sum of Numbers is : " + sum);
        }


        //12.   Count Vowels in String
        static void CountVowels()
        {
            //Console.Write("Enter String to Count Vowels : ");
            //string str1 = Convert.ToString(Console.ReadLine());  // Nikhil Vishwakarma

            string str1 = CheckString("Enter String to Count Vowels : ");

            int count = 0;
            foreach (char chr in str1.ToLower())
            {
                if (chr == 'a' || chr == 'e' || chr == 'i' || chr == 'o' || chr == 'u')
                {
                    count++;
                }
            }
            Console.WriteLine("The Number of Vowels is : " + count);
        }


        //  This is the method to check User Input value is integer or not
        public static int CheckInteger(string massege)
        {
            while (true)
            {
                Console.Write(massege);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int number))
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("Please Enter Integer Value");
                }
            }
        }

        public static string CheckString(string message)
        {

            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                bool isValid = true;

                foreach (char ch in input)
                {
                    if (!char.IsLetter(ch)) // agar letter nahi hai
                    {
                        isValid = false;
                        break;
                    }
                }
                if (!isValid || string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter only string value!");
                }
                else
                {
                    return input; 
                }
            }
        }
    }
}

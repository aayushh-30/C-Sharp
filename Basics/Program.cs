Console.WriteLine("Here will cover all the basics");

// string name = "Ayush";
// Console.WriteLine("Hello, "+name);

// string userInput = Console.ReadLine();
// Console.WriteLine("Input is "+userInput);

// int age = 25;
// float salary = 50.025F;
// const int numberOfHands = 2;

// Console.WriteLine(salary);

// Type Casting : Implicit and Explicit

// Small -> Big (Implicit)
// Big -> Small (Explcit)

// int num1 = 21;
// float num2 = num1;

// int num3 = (int)num2;
// bool b1 = Convert.ToBoolean(num3);

// int marks = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("I got "+marks+" this year.");


// int maxi = Math.Max(21,34);
// Console.WriteLine(maxi);

// Length is a property of the string.
// ToUpper(), ToLower() are functions, they returns copy of the string.

// Interpolation
// string FN = "Ayush";
// string LN = "Kumar";

// Console.WriteLine($"My name is {FN} {LN}");

// static void Fun1(int num1)
// {
//     Console.WriteLine($"Number recieved : {num1}");
    
// };

// Fun1(10);

// string num = "100";

// if(int.TryParse(num,out int number))
// {
//     Console.WriteLine(num);
// }
// else
// {
//     Console.WriteLine("Conversion Failed");
// }

// string s1 = "Ayush";
// string s2 = "KAyush";

// Console.WriteLine(string.Compare(s1,s2));

// int[] arr1 = new int[5];

// double k = double.Parse("25.3");
// Console.WriteLine(k);

// static int Fun(int num)
// {
//     return num;
// }

// Fun(19);

// int[] arr = {1,2,3,4};

// for(int i = 0; i < arr.Length; i++)
// {
//     System.Console.WriteLine(arr[i]);
// }

// foreach(int i in arr)
// {
//     Console.WriteLine(i);
// }

// class Student
// {
//     public string name;
//     public int age;

//     public Student(string Name,int Age)
//     {
//         name = Name;
//         age = Age;
//     }
// }

//int num1 = 12;
// int? num2 = 20;

// // Methods of value Extraction

// // Method 1
// if(num2 is int k)
// {
//     System.Console.WriteLine("Num2 is {0}",k);
// }
// else
// {
//     System.Console.WriteLine("Num2 is Empty");
// }

// // Method 2
// if (num2.HasValue)
// {
//     System.Console.WriteLine($"Num2 is {num2}");
// }
// else
// {
//     System.Console.WriteLine("Num2 is Empty!");
// }

// int? num3 = null;

// int r1 = num3.GetValueOrDefault(); // Default is 0;
// int r2 = num3.GetValueOrDefault(-1); // Default is set to -1;

int Fun1(ref int num1,out int num2,in int num3)
{
    num1 += 10;
    num2 = num1 + num3;
    return num1;
}

int num1 = 10;
int num2;
int num3 = 20;
int result = Fun1(ref num1,out num2,in num3);
Console.WriteLine($"Result is {result} and num2 is {num2}");
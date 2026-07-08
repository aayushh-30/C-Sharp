using System.Collections;
using System.Collections.Generic;

List<int> ls1 = new List<int>();
List<int> ls2 = [1,2,3,4,5,6];
List<string> fruits = new List<string>(){"Apple","Mango","Banana"};

// for(int i = 0; i < 10; i++)
// {
//     ls1.Add(i);
//     System.Console.WriteLine("Count : {0} Capacity : {1}",ls1.Count,ls1.Capacity);
    
// }

ls1.Add(10);
ls1.Add(20);
ls1.Add(30);
ls1.Sort();
ls1.Reverse();

ls1.AddRange([100,200]);

// Console.WriteLine(ls1.Count);
// Console.WriteLine(ls1.Capacity);
// Console.WriteLine(ls1.Find(x => x > 10));
// Console.WriteLine(ls1.FindAll(x => x > 10));
// Console.WriteLine(ls1.Contains(21));
// Console.WriteLine(ls1.IndexOf(10));

// foreach(int i in ls1)
// {
//     System.Console.WriteLine(i);
// }

// Dictionary

// Dictionary<int,string> dict = new Dictionary<int, string>();

// dict.Add(1,"A");
// dict.Add(2,"B");
// dict.Add(3,"C");

// static Dictionary<int,int> CountFrequency(List<int> arr1)
// {
//     Dictionary<int,int> dict = new Dictionary<int, int>();
//     foreach(int i in arr1)
//     {
//         if (dict.ContainsKey(i))
//         {
//             dict[i]++;
//         }
//         else
//         {
//             dict[i] = 1;
//         }
//     }

//     return dict;
// }

// List<int> arr = [1,20,2,2,1,23,34];
// var ans = CountFrequency(arr);

// foreach(var (key,val) in ans)
// {
//     System.Console.WriteLine("{0} --> {1}",key,val);
// }

// foreach(var i in ans)
// {
//     System.Console.WriteLine("{0} --> {1}",i.Key,i.Value);
// }

// foreach(int i in ans.Keys)
// {
//     System.Console.WriteLine($"{i} --> {ans[i]}");

// }


HashSet<int> hs = new(){1,2,1,1,2};
System.Console.WriteLine(hs.Count);
System.Console.WriteLine(hs.Contains(1));
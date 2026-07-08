using System;
using System.Data.Common;

namespace MobileWorld
{
    class Phone
    {
        public string? name;
        public string? model;
        public int? price;

        private string modelId;
        public string ModelId
        {
            get
            {
                return ModelId;
            }
            set
            {
                ModelId = value;
            }
        }

        public int SimSlots { get; private set; } = 2;

        static Phone()
        {
            System.Console.WriteLine("This is Static Constructor.");
        }
        public Phone():this("Unknown","Unknown",0)
        {
            System.Console.WriteLine("This is the Default Constructor");
        }

        public Phone(string n,string m,int p)
        {
            name = n;
            model = m;
            price = p;
            
        }
        
        public void display()
        {
            Console.WriteLine("Name : " + name);
            Console.WriteLine("Model : " + model);
            Console.WriteLine("Price : " + price);
        }
    }
    
    // class OuterClass
    // {
    //     public class InnerClass
    //     {
    //         public int val;
    //         public InnerClass(){
    //             System.Console.WriteLine("Default Const");
    //         }
    //     }
    // }
    
    class Human
    {
        public char sex;
        public int age;
        
        public readonly int k = 90;

        public Human(char Sex,int Age = 0)
        {
            sex = Sex;
            age = Age;
        }

        
    }
    
    class Program
    {
        static int Square(int num) => num * num;
        static void Main(string[] args)
        {
            Phone P1 = new Phone();
            P1.name = "Redmi";
            P1.model = "Redmi 12 5G";
            P1.price = 15000;

            Phone P2 = P1;
            P2.price = 20000;
            //P1.display();

            Phone P3 = new Phone("Samsumg","Samsung S25",50000);
            P3.display();

            Phone P4 = new Phone();
            P4.display();

            // OuterClass.InnerClass a = new OuterClass.InnerClass();

            Human h1 = new Human('M',20);
            System.Console.WriteLine(h1.age);
        }
    }

}






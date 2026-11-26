using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int x = 5;
            //int y = 10;
            //Console.WriteLine($"Исходные значения: x = {x}, y = {y}");
            //SwapWithoutRef( x, y );
            //Console.WriteLine($"После SwapWithouRef: x = {x}, y = {y} ");
            //SwapWithRef(ref x, ref y);
            //Console.WriteLine($"После SwapWithRef: x = {x}, y = {y}");
            Person person1 = new Person ("Алексей",30);
            Person person2 = new Person("Мария", 25);

            Console.WriteLine("Исходные данные:");
            Console.WriteLine(person1);
            Console.WriteLine(person2);

            Console.WriteLine("\n--- Попытка сброса БЕЗ ref ---");
            ResetPersonWithoutRef(person1);
            if (person1 != null)
                Console.WriteLine($"person1 не null: {person1}");
            else
                Console.WriteLine("person1 is null");

            Console.WriteLine("\n--- Попытка сброса С ref ---");
            ResetPersonWithRef(ref person2);
            if (person2 != null)
                Console.WriteLine($"person2 не null: {person2}");
            else
                Console.WriteLine("person2 is null : Name: null, Age: null");

            Console.WriteLine("\n--- Изменение состояния объекта ---");
            ChangePersonName(person1, "Петр");
            Console.WriteLine(person1);

        }

        static void ResetPersonWithoutRef(Person p)
        {
            p = null;
            Console.WriteLine($"Внутри ResetPersonWithoutRef: person == null -> {p == null}");
        }

        static void ResetPersonWithRef(ref Person p)
        {
            p = null;
            Console.WriteLine($"Внутри ResetPersonWithRef: person == null -> {p == null}");
        }

        static void ChangePersonName(Person p, string newName)
        {
            if (p != null)
            {
                p.Name = newName;
            }
        }
        //static void SwapWithoutRef( int a, int b)
        //{
        //    int temp = a; 
        //    a = b;
        //    b = temp;
        //    Console.WriteLine($"Внутри SwapWithoutRef: a = {a}, b = {b}");
        //
        //}

        //static void SwapWithRef( ref int a, ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //    Console.WriteLine($"Внутри SwapWithRef: a = {a}, b = {b}");
        //}
    }
}

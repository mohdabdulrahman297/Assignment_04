using Assignment_04;
using System.ComponentModel;
using static System.Net.WebRequestMethods;

//1. Describe the problem generics address.
//Generics solve the problem of reusable type‑safe code. Without generics, you have to use object or repeated similar classes for different types, which leads to boxing/unboxing, runtime errors, and duplicated code. Generics let you define classes, methods, and collections once and reuse them with any type while still having compile‑time type safety.

//2. How would you create a list of strings, using the generic List class?
//csharp
//List<string> names = new List<string>();
//or in C# 9+ with target‑typing:

//csharp
//List<string> names = new();
//This creates a strongly typed list that can only hold string values.

//3. How many generic type parameters does the Dictionary class have?
//Dictionary<TKey, TValue> has two generic type parameters: TKey for the key type and TValue for the value type.

//4. True/False.When a generic class has multiple type parameters, they must all match.
//False.
//Each type parameter is independent; they can all be different types (for example, Dictionary<string, int>).

//5. What method is used to add items to a List object?
//The Add method adds items to a List<T>.
//Example:

//csharp
//names.Add("Alice");
//6.Name two methods that cause items to be removed from a List.
//Two common removal methods are:

//Remove(T item) − removes the first occurrence of a specific item.

//RemoveAt(int index) − removes the item at a given index.

//7. How do you indicate that a class has a generic type parameter?
//You put <T> (or <T, U,...>) after the class name :

//csharp
//class MyClass<T> { }
//This declares MyClass as a generic class with at least one generic type parameter T.

//8. True/False. Generic classes can only have one generic type parameter.
//False.
//A generic class can have multiple type parameters, for example:

//csharp
//class MyPair<T, U> { }
//9.True / False.Generic type constraints limit what can be used for the generic type.
//True.
//Constraints like where T : class, where T : new(), or where T : IComparable restrict which types can be used for T.

//10. True/False. Constraints let you use the methods of the thing you are constraining to.
//True.
//For example, if T : IComparable<T>, inside the generic class you can safely call item.CompareTo(...) because the compiler knows that item implements IComparable<T>.

// Question 1: 

//using System;

//namespace Assignment_04
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // Test with integers
//            MyStack<int> numberStack = new MyStack<int>();
//            numberStack.Push(10);
//            numberStack.Push(20);
//            numberStack.Push(30);

//            Console.WriteLine("Integer stack Count: " + numberStack.Count());

//            Console.WriteLine("Popped: " + numberStack.Pop());
//            Console.WriteLine("Popped: " + numberStack.Pop());
//            Console.WriteLine("Popped: " + numberStack.Pop());

//            Console.WriteLine("Integer stack Count after pops: " + numberStack.Count());

//            // Test with strings
//            MyStack<string> nameStack = new MyStack<string>();
//            nameStack.Push("Mohammed");
//            nameStack.Push("Rahman");

//            Console.WriteLine("\nString stack Count: " + nameStack.Count());
//            Console.WriteLine("Popped: " + nameStack.Pop());
//            Console.WriteLine("String stack Count after pop: " + nameStack.Count());
//        }
//    }
//}

// Question 2:
//using System;

//namespace Assignment_04
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            MyList<string> names = new MyList<string>();

//            names.Add("Mohammed");
//            names.Add("Rahman");
//            names.Add("Ali");

//            Console.WriteLine("Item at index 1: " + names.Find(1));
//            Console.WriteLine("Contains Ali? " + names.Contains("Ali"));

//            names.InsertAt("Ahmed", 1);
//            Console.WriteLine("After insert at index 1: " + names.Find(1));

//            Console.WriteLine("Removed item: " + names.Remove(2));
//            Console.WriteLine("Contains Rahman? " + names.Contains("Rahman"));

//            names.DeleteAt(0);
//            Console.WriteLine("Item now at index 0: " + names.Find(0));

//            names.Clear();
//            Console.WriteLine("List cleared successfully.");
//        }
//    }
//}

// Question 3:
GenericRepository<Student> studentRepo = new GenericRepository<Student>();

Student s1 = new Student(1, "Mohammed");
Student s2 = new Student(2, "Rahman");

studentRepo.Add(s1);
studentRepo.Add(s2);

studentRepo.Save();

Console.WriteLine("All Students:");
foreach (var student in studentRepo.GetAll())
{
    Console.WriteLine("Id: " + student.Id + ", Name: " + student.Name);
}

Console.WriteLine("----------------------");

Student foundStudent = studentRepo.GetById(1);
Console.WriteLine("Found Student: " + foundStudent.Name);

studentRepo.Remove(s1);

Console.WriteLine("----------------------");
Console.WriteLine("After Removing Student 1:");

foreach (var student in studentRepo.GetAll())
{
    Console.WriteLine("Id: " + student.Id + ", Name: " + student.Name);
}
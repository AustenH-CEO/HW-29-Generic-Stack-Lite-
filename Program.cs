// This program will use generics and collections
// Austen Hernandez
// 6/16/26

using System.Net.Http.Headers;
using System.Security.Cryptography;

public class Program
{
    public static void Main()
    {
        SimpleStack<int> intStorage = new SimpleStack<int>();
        SimpleStack<Human> humanStorage = new SimpleStack<Human>(); //Ethically questionable
        Human human1 = new Human("Greg", 25);
        Human human2 = new Human("Lacy", 34);
        intStorage.Push(1);
        intStorage.Push(5);
        intStorage.Push(10);
        intStorage.Peek();
        Console.WriteLine(intStorage.Pop());
        Console.WriteLine(intStorage.Pop());
        Console.WriteLine(intStorage.Pop());
        intStorage.Peek();
        humanStorage.Push(human1);
        humanStorage.Push(human2);
        humanStorage.Peek();
        humanStorage.Pop();
        humanStorage.Pop();
        humanStorage.Pop();

    }
}

public class SimpleStack<T>
{
    private List<T> list = new List<T>();
    public void Push(T item)
    {
        list.Add(item);
    }
    public T? Pop()
    {
        if (list.Count() == 0)
        {
            T itemNUll = default;
            Console.WriteLine("List is empty.");
            return itemNUll;
        }
        else
        {
            T item = list.Last();
            list.Remove(list.Last());
            if (item is Human human)
            {
                Console.WriteLine(human.Name + " " + human.Age + " removed.");
            }
            else
            {
                Console.WriteLine("Item Removed: ");
            }
            return item;
        }
    }
    public void Peek()
    {
        Console.WriteLine("List Contents:");
        if (list.Count() == 0)
        {
            Console.WriteLine("List is empty.");
        }
        else
        {
            foreach (T item in list)
            {
                if (item is Human human)
                {
                    Console.WriteLine(human.Name + " " + human.Age);
                }
                else
                { 
                    Console.WriteLine(item);
                }
            }
        }
        Console.WriteLine("-------");
    }
}
public class Human
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Human(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
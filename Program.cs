using System;
using System.Diagnostics.CodeAnalysis;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter name and get matched with a new hobby");
        string name = Console.ReadLine();

        string hobby = GetRandomHobby();

        Console.WriteLine($"{name} is now a {hobby}!"); 
    }
    static string GetRandomHobby()
    {
        string[] hobbies =
        {
            "magician",
            "painter",
            "frog kisser",
            "dancer"

        };
        Random random = new Random();

        int randomIndex = random.Next(hobbies.Length);
        return hobbies[randomIndex]; 
    }
}

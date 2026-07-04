using System;

namespace HelloApp
{
    class Program
    {
        static void Main(string[] args)
        {
            SayHello();
            GreetWhite();
            GreetBlack();
        }

        static void SayHello()
        {
            Console.WriteLine("hello");

        }

        static void GreetWhite()
        {
            Console.WriteLine("hello white");
        }

        static void GreetBlack()
        {
            Console.WriteLine("hello black");
        }
    }
}
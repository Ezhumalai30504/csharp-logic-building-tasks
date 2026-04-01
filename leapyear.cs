using System;

namespace Leap
{
    class LeapYear
    {
        static void Main()
        {
            Console.Write("Enter a year:");
            int year = int.Parse(Console.ReadLine());

            if(year % 4 == 0)
            {
                if(year % 100 == 0)
                {
                    if(year % 400 == 0)
                    {
                        Console.WriteLine("This is Leap Year");
                    }
                    else{
                        Console.WriteLine("This is not Leap Year");
                    }
                }
                else{
                    Console.WriteLine("This is Leap Year");
                }
            }
            else
            {
              Console.WriteLine("This is not Leap Year");
            }
        }
    }
}
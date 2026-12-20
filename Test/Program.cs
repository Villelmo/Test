using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            System.DateTime currentTime = System.DateTime.Now;

            Time t = new Time(currentTime);

            int theHour = 0;
            int theMinute = 0;
            int theSecond = 0;
            t.GetTime(theHour, theMinute, theSecond);
            System.Console.WriteLine(currentTime);
            System.Console.WriteLine("Current time: {0}:{1}:{2}",theHour, theMinute, theSecond);
            System.Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class Clock
    {
       
        private int hour;
        private int minute;
        private int second;

        public Clock()
        {
            hour = 12;
            minute = 0;
            second = 0;
        }

        
        public Clock(int h, int m, int s)
        {
            hour = (h >= 0 && h < 24) ? h : 0;
            minute = (m >= 0 && m < 60) ? m : 0;
            second = (s >= 0 && s < 60) ? s : 0;
        }

        
        public void Increment()
        {
            second++;
            if (second == 60)
            {
                second = 0;
                minute++;
                if (minute == 60)
                {
                    minute = 0;
                    hour++;
                    if (hour == 24)
                    {
                        hour = 0;
                    }
                }
            }
        }

       
        public void Display()
        {
            Console.WriteLine($"Time: {hour:D2}:{minute:D2}:{second:D2}");
        }

        
        public int getHour()
        {
            return hour;
        }

        public int getMinute()
        {
            return minute;
        }

        public int getSeconds()
        {
            return second;
        }
    }

    class D
    {
        static void Main(string[] args)
        {
            
            Clock clock1 = new Clock();
            clock1.Display();
            clock1.Increment();
            clock1.Display();

            Clock clock2 = new Clock(23, 59, 59);
            clock2.Display();
            clock2.Increment();
            clock2.Display();


            Console.WriteLine("Hour: " + clock2.getHour());
            Console.WriteLine("Minute: " + clock2.getMinute());
            Console.WriteLine("Second: " + clock2.getSeconds());

            Console.ReadLine();
        }
    }
}

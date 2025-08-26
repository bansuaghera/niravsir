using System;

namespace niravsir
{
    class Time
    {
        public int Hours;
        public int Minutes;
        public int Seconds;

        public void IncrementSeconds()
        {
            Seconds++;

            if (Seconds >= 60)
            {
                Seconds = 0;
                Minutes++;

                if (Minutes >= 60)
                {
                    Minutes = 0;
                    Hours++;

                    if (Hours >= 24)
                    {
                        Hours = 0;
                    }
                }
            }
        }

        public void Display()
        {
            Console.WriteLine($"{Hours:D2}:{Minutes:D2}:{Seconds:D2}");
        }
    }

    class Program
    {
        static void Main()
        {
            dynamic currentTime = new Time();
            currentTime.Hours = 11;
            currentTime.Minutes = 59;
            currentTime.Seconds = 59;

            Console.WriteLine("Original time:");
            currentTime.Display();

            currentTime.IncrementSeconds();

            Console.WriteLine("Updated time:");
            currentTime.Display();
        }
    }
}

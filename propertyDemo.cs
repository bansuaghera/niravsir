using System;

namespace niravsir
{
    public class Demo1
    {
        // Variable declarations must end with a semicolon, not a colon.
        private int x;
        private int y;

        public int X
        {
            set { x = value; }
        }

        public int Y
        {
            set { y = value; }
        }

        // The inner class should be within the same scope as the main class members.
        // It's a common practice to make fields private.
        internal class PropertyDemo
        {
            public static void Main(string[] args)
            {
                Demo1 d = new Demo1();
                d.X = 50;
                d.Y = 150;
                Console.WriteLine("X value:" + d.X);
                Console.WriteLine("Y value:" + d.Y);
                Console.WriteLine("Sum:" + (d.X + d.Y));
            }
        }
    }
}
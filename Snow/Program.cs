using System;
using System.Threading;

namespace Snow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Console.ForegroundColor = ConsoleColor.White;

            int width = Console.WindowWidth;
            int height = Console.WindowHeight;

            Random random = new Random();

            // Снежинки
            int count = 100;
            int seeds = 5;
            int[] x = new int[count];
            int[] y = new int[count];
            int[] r = new int[count];
            int[] randomStop = new int[count];

            for (int i = 0; i < count; i++)
            {
                x[i] = random.Next(width);
                y[i] = random.Next(height);
                r[i] = random.Next(seeds);
                randomStop[i] = random.Next(10);
            }





            while (true)
            {
                Console.Clear();
                for (int i = 0; i < count; i++)
                {
                    Console.SetCursorPosition(x[i], y[i]);

                    switch (r[i])
                    {
                        case 0:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine("*");
                            if (x[i] <= width - 2) x[i]++;
                            Console.ResetColor();
                            break;
                        case 1:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine("+");
                            if (x[i] <= width - 2) x[i]++;
                            Console.ResetColor();
                            break;
                        case 2:
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("#");
                            Console.ResetColor();
                            break;
                        case 3:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("/");
                            Console.ResetColor();
                            break;
                        case 4:
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("~");
                            Console.ResetColor();
                            break;


                    }

                    if (y[i] >= height - 2)
                    {
                        if (randomStop[i] <= 5)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            y[i]--;

                            randomStop[i] = random.Next(7);
                        }
                        else
                        {

                            y[i] = 0;
                            r[i] = random.Next(seeds);
                            x[i] = random.Next(width);
                            randomStop[i] = random.Next(10);

                        }

                    }
                    else
                    {
                        y[i]++;
                    }
                }


                Thread.Sleep(50);
            }



        }
    }
}

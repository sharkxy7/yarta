using System;
 namespace yarta
 {
    class Program
    {
        static void Main(string[] args)
        {
           int jamnatal = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("skriv ett heltal");
                int ta1 = int.Parse(Console.ReadLine());
                if (ta1 % 2 == 0)
                {
                    jamnatal = jamnatal + 1;



                }


            }
                     Console.WriteLine("Du gav " + jamnatal + " jamna tal");


        }
    }
 }


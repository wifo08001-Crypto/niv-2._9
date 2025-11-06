using System;
namespace nivå2._9
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många X per grupp?");
            int X = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O per grupp?");
            int O = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O-Mönster pre rad?");
            int Og = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många rader?");
            int rad = int.Parse(Console.ReadLine());
            string mönster = new string('X', X) + '-' + new string('O', O) + '-';
            string mön = new string('X', X);
            for (int i = 0; i < rad; i++)
            {
                string radText = "";
                for (int j = 0; j < Og; j++)
                {
                    Console.Write(mönster);
                }
                Console.Write(mön);
                Console.WriteLine();
            }
        }
    }
}
namespace VinosBlancos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] wineAmount = { 175134, 175388, 172818, 142709, 151437, 152620, 150979, 152210, 149450, 154398, 150160 };
            wineAmount[5] += 35432;
            Console.WriteLine (wineAmount[5]);
            Console.WriteLine("");
            Array.Sort(wineAmount);
            Array.Reverse(wineAmount);
            foreach (int l in wineAmount)
            {
                Console.WriteLine(l);
            }
            const int max = 175388;
            const byte maxStar = 100;
            for (int i = 0; i < wineAmount.Length; i++)
            {
                int star = maxStar * wineAmount[i] / max;
                for (int j = 0; j < star; j++)
                {
                    Console.Write ("*");
                }
                Console.WriteLine("");
            }
            
        }
    }
}

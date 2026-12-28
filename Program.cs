namespace _20261228_AgregationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Polyline pl1 = new Polyline(new Point(61, 12), new Point(13, 21));

            pl1.Add(new Point(41, 22));

            if (pl1.Find(13, 21))
            {
                Console.WriteLine("(13, 21) - Point found!");
            }
            else
            {
                Console.WriteLine("(13, 21) - Point not found!");
            }

            if (pl1.Find(31, 13))
            {
                Console.WriteLine("(31, 13) - Point found!");
            }
            else
            {
                Console.WriteLine("(31, 13) - Point not found!");
            }

            ConsoleViewer.Drow(pl1);
        }
    }
}

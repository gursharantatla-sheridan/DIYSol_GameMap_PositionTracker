namespace DIYSol_GameMap_PositionTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // initialize starting position at (0, 0)
            Position currentPos = new Position(0, 0);

            // list to store each move for the path summary
            List<Position> pathHistory = new List<Position>();
            pathHistory.Add(currentPos);

            string input = "";

            Console.WriteLine("2d game map tracker (grid size: 10x10)");
            Console.WriteLine("commands: up, down, left, right, exit");

            while (input != "exit")
            {
                Console.WriteLine($"\ncurrent position: {currentPos}");
                Console.Write("enter command: ");
                input = Console.ReadLine().ToLower();

                if (input != "exit")
                {
                    currentPos.Move(input);

                    // store the updated position in history
                    pathHistory.Add(currentPos);
                }
            }

            // display path summary
            Console.WriteLine("\n--- path summary ---");
            foreach (Position p in pathHistory)
            {
                Console.WriteLine(p.ToString());
            }
        }
    }
}

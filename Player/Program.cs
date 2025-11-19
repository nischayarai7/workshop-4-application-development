namespace Player
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create one object using default constructor.

            Player player1 = new Player();

            // Since default constructor doesn't set field values, they'll be default values:
            Console.WriteLine($"Player 1 - Name: {player1.playerName}, Level: {player1.level}, Health: {player1.health}");

            Console.WriteLine();

            //Create another object using parameterized constructor
            Player player2 = new Player("Tarzan", 80, 100);

            Console.WriteLine($"Player 2 - Name: {player2.playerName}, Level: {player2.level}, Health: {player2.health}");
            Console.WriteLine();

        }
    }
}

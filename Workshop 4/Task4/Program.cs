using System;
using Task4;

class Program
{
    static void Main()
    {
        // Create object using default constructor
        Player player1 = new Player();
        player1.playerName = "Default Player";
        player1.level = 1;
        player1.health = 100;

        // Create object using parameterized constructor
        Player player2 = new Player("Hero", 5, 150);

        // Print values
        Console.WriteLine("\nPlayer 1 (Default Constructor):");
        Console.WriteLine($"Name: {player1.playerName}, Level: {player1.level}, Health: {player1.health}");

        Console.WriteLine("\nPlayer 2 (Parameterized Constructor):");
        Console.WriteLine($"Name: {player2.playerName}, Level: {player2.level}, Health: {player2.health}");
    }
}
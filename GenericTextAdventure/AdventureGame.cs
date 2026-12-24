namespace GenericTextAdventure {
    internal class AdventureGame {
        enum Location {
            Camp,
            Cave
        }
        
        static void Main(String[] args) {
            bool isPlaying = true;

            int health = 10;
            int gold = 0;

            Location currentLocation = Location.Camp;

            Console.Clear();
            
            Console.WriteLine(@"   _______________________________");
            Console.WriteLine(@" / \                               \.");
            Console.WriteLine(@"|   |              **              |.");
            Console.WriteLine(@" \_ |    Generic Text Adventure    |.");
            Console.WriteLine(@"    |           Welcome!           |.");
            Console.WriteLine(@"    |              **              |.");
            Console.WriteLine(@"    |    __________________________|___");
            Console.WriteLine(@"    |   /                             /.");
            Console.WriteLine(@"    \__/_____________________________/.");         
   
            Console.Write("\nWhat is your name?: ");
            string playerName = Console.ReadLine();

            Console.WriteLine($"\nGreetings, {playerName}!");
            Console.WriteLine("Your adventure begins...\n");

            while (isPlaying == true) {
                if (currentLocation == Location.Camp) {
                    Console.WriteLine("You are at the campfire. Enter the cave?");
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Available commands: Yes/No/Stats/Quit\n");
                } else if (currentLocation == Location.Cave) {
                    Console.WriteLine("You are in a dark cave. Go back to camp?");
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Available commands: Yes/No/Stats/Quit\n");
                }

                Console.Write(">> ");
                string choice = Console.ReadLine().ToLower();

                Console.WriteLine();

                if (choice == "yes") {
                    if (currentLocation == Location.Camp) {
                        currentLocation = Location.Cave;
                        Console.WriteLine("You bravely step into the darkness and trip on a rock, losing 2 health.");
                        Console.WriteLine("You find 10 gold coins!\n");
                        gold = gold + 10;
                        health = health - 2;
                    } else if (currentLocation == Location.Cave) {
                        currentLocation = Location.Camp;
                        Console.WriteLine("The cave is dark and scary. You head back to camp to warm by the fire.");
                    }
                } else if (choice == "no") {
                    if (currentLocation == Location.Camp) {
                        Console.WriteLine("You decide to stay at camp. Probably safer.");
                    } else if (currentLocation == Location.Cave) {
                        Console.WriteLine("You decide to stay in the cave. It's quite dark.");
                    }
                } else if (choice == "stats") {
                    Console.WriteLine(" +------------------+");
                    Console.WriteLine($" | Health: {health}       |");
                    Console.WriteLine($" | Gold: {gold}          |");
                    Console.WriteLine($" | Location: {currentLocation}   |");
                    Console.WriteLine(" +------------------+\n");
                } else if (choice == "quit") {
                    Console.WriteLine("Your adventure has come to an end.");
                    isPlaying = false;
                } else {
                    Console.WriteLine("I don't understand that.");
                }

                if (health <= 0) {
                    Console.WriteLine("You collapse from exhaustion.");
                    Console.WriteLine("GAME OVER");
                    isPlaying = false;
                } 
            }
        }
    }
}

namespace GenericTextAdventure
{
    internal class Program
    {
        enum Location
        {
            Camp,
            Cave
        }
        
        static void Main(String[] args)
        {
            bool isPlaying = true;

            int health = 10;
            int gold = 0;

            Location currentLocation = Location.Camp;

            Console.Clear();
            
            Console.WriteLine("Generic Text Adventure");

            Console.WriteLine("What is your name? ");
            string playerName = Console.ReadLine();

            Console.WriteLine($"Greetings, {playerName}!");
            Console.WriteLine("Your adventure begins...");

            while (isPlaying == true)
            {
                if (currentLocation == Location.Camp)
                {
                    Console.WriteLine("You are at the campfire. Enter de cave? (yes/no/stats/quit");
                }
                else if (currentLocation == Location.Cave)
                {
                    Console.WriteLine("You are in a dark cave. Go back to camp? (yes/no/stats/quit");
                }
                
                // Console.WriteLine("You stand at the entrance of a large, dark cave.");

                // Console.WriteLine("Do you want to enter? (yes/no) ");
                string choice = Console.ReadLine();

                if (choice == "yes")
                {
                    if (currentLocation == Location.Camp)
                    {
                        currentLocation = Location.Cave;
                        Console.WriteLine("You bravely step into the darkness and trip on a rock, losing 2 health.");
                        Console.WriteLine("You find 10 gold coins!");
                        gold = gold + 10;
                        health = health - 2;
                    }
                    else if (currentLocation == Location.Cave)
                    {
                        currentLocation = Location.Camp;
                        Console.WriteLine("The cave is dark and scary. You head back to camp to warm by the fire.");
                    }
                    
                }
                else if (choice == "no")
                {
                    // currentLocation = Location.Camp;
                    if (currentLocation == Location.Camp)
                    {
                        Console.WriteLine("You decide to stay at camp. Probably safer.");
                    } 
                    else if (currentLocation == Location.Cave)
                    {
                        Console.WriteLine("You decide to stay in the cave. It's quite dark.");
                    }
                }
                else if (choice == "stats")
                {
                    Console.WriteLine($"Health: {health}");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Location: {currentLocation}");
                }
                else if (choice == "quit")
                {
                    Console.WriteLine("Your adventure has come to an end.");
                    isPlaying = false;
                }
                else
                {
                    Console.WriteLine("I don't understand that.");
                }

                if (health <= 0)
                {
                    Console.WriteLine("You collapse from exhaustion.");
                    Console.WriteLine("GAME OVER");
                    isPlaying = false;
                } 
            }
        }
    }
}

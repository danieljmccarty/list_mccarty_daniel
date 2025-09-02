using System;
using System.Collections.Generic;

namespace List_mccarty_daniel
{
    class program
    {

        static void Main(string[] args)
        {
            List<string> games = new List<string>
            {
                "bioshock",
                "Doom",
                "lies of P",
                "minecraft",
                "crow country",
            };

            string[] otherGames = new string[]
            {
                "batmin",
                "dark revival",
            };

            foreach(string game in games)
            {
                Console.WriteLine(game);
            }

            Console.WriteLine($"\nGames in List: {games.Count}");

            games.AddRange(otherGames);

            Console.WriteLine($"\nGames in List: {games.Count}");

            if( games.Contains("Doom"))
            {
                // demon screeming
                Console.WriteLine("\nAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA! said the demon i made into paste");
            }
            else
            {
                games.Add("Doom");
            }
            int myInt = 6;

            if(myInt < games.Count)
            {
                games.RemoveAt(myInt);
            }
            else
            {
                Console.WriteLine("\nGame not found!");
            }
            // all games in the list
            Console.WriteLine("\nall games in the list:");
            foreach(string game in games)
            {
                Console.WriteLine(game);
            }

            games.Sort();

            // sorted games list
            Console.WriteLine("\nsorted games list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            string[] newList = new string[games.Count];

            games.CopyTo(newList);

            games.Clear();

            // new list
            Console.WriteLine("\nNew List:");
            foreach (string game in newList) 
            {
                Console.WriteLine(game);
            }
        }
    }
}
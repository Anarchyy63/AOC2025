using System;
using System.IO;

namespace AOC.Lock
{
    public class FileReader
    {
        public static void Main()
        {
            //Read all rotation instructions from the input file
            string[] lines = File.ReadAllLines("Puzzle Input.txt");

            //Set the initial starting position to 50 and set the initial zeroCount to 0
            int position = 50;
            int zeroCount = 0;

            //Code to start processing each rotation
            foreach (string line in lines)
            {
                //Parse the direction and distance
                char direction = line[0]; //Sets the first character in the line as the direction
                int distance = int.Parse(line.Substring(1)); //Sets the rest as the number

                //Calculate new position based on the direction
                if (direction == 'R')
                {
                    position = (position + distance) % 100;
                }
                else if (direction == 'L')
                {
                    position = (position - distance) % 100;

                    //Handle negative wrapping
                    if (position < 0)
                    {
                        position += 100;
                    }
                }

                //Check if we landed on 0
                if (position == 0)
                {
                    zeroCount++;
                }
            }

            //Display the Answer
            Console.WriteLine($"The password is: {zeroCount}");
        }
    }
}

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

                //Calculate new position and count zeros based on the direction
                if (direction == 'R')
                {
                    // Count zero crossings going right
                    zeroCount += (position + distance) / 100;
                    position = (position + distance) % 100;
                }
                else if (direction == 'L')
                {
                    // Count zero crossings going left
                    if (position > 0)
                    {
                        // We cross 0 after 'position' clicks, then every 100 clicks after that
                        if (distance >= position)
                        {
                            zeroCount += 1 + (distance - position) / 100;
                        }
                    }
                    else // position == 0
                    {
                        // Starting at 0, first crossing is after 100 clicks
                        zeroCount += distance / 100;
                    }

                    position = (position - distance) % 100;

                    //Handle negative wrapping
                    if (position < 0)
                    {
                        position += 100;
                    }
                }
            }

            //Display the Answer
            Console.WriteLine($"The password is: {zeroCount}");
        }
    }
}

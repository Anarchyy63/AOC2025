using System;
using System.IO;
using System.Linq;

//Read all text from the Input.txt file
string input = File.ReadAllText("Input.txt");

//Split the input by commas to get individual range strings
string[] ranges = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => r.Trim())
                        .ToArray();

//Store the sum of all invalid IDs
long totalSum = 0;

//Process each range one at a time
foreach (string range in ranges)
{
    //Split each range by the dash to separate start and end
    //11-22 becomes "11" , "22"
    string[] parts = range.Split('-');

    //Convert the string numbers to long integers
    //Use long and not int to handle large ID values
    long start = long.Parse(parts[0]);
    long end = long.Parse(parts[1]);

    //Check every number in this range from start to end
    for (long id = start; id <= end; id++)
    {
        //Check if this ID is invalid (repeated pattern)
        if (isInvalidId(id))
        {
            //If invalid, add it to the total sum
            totalSum += id;
        }
    }
}

//Print answer
Console.WriteLine($"Total Sum equals: {totalSum}");

//Determine if an ID is invalid (has a repeated digit pattern)
bool isInvalidId(long id)
{
    //Convert number to string
    string idStr = id.ToString();

    //Get length of ID
    int length = idStr.Length;

    //Try all possible pattern lengths from 1 to half the ID length
    for (int patternLength = 1; patternLength <= length / 2; patternLength++)
    {
        //Check if total length is divisible by pattern length
        if (length % patternLength == 0)
        {
            //Calculate how many times the pattern would repeat
            int repeatCount = length / patternLength;

            //We need at least 2 repititions to consider it invalid
            if (repeatCount >= 2)
            {
                //Extract the pattern from the start of the ID
                string pattern = idStr.Substring(0, patternLength);

                //Skip patterns that start with 0
                if (pattern[0] == '0')
                {
                    continue; //Skips pattern to move on to the next
                }

                //Check if pattern repeats through entire ID
                bool isRepeating = true;

                //Loop through each repetition of the pattern
                for (int i = 1; i < repeatCount; i++)
                {
                    //Extract the next chunk of the ID
                    string chunk = idStr.Substring(i * patternLength, patternLength);

                    //If chunk doesnt match the pattern, its doesnt repeat
                    if (chunk != pattern)
                    {
                        isRepeating = false;
                        break; //No need to check further
                    }
                }

                //If we found a repeating pattern, ID is invalid
                if (isRepeating)
                {
                    return true;
                }
            }
        }
    }

    //If no repeating patterns found, ID is valid
    return false;
}
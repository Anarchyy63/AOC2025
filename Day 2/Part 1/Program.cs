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

    //ID must have an even length to split into halves
    if (length % 2 != 0)
    {
        return false;
    }

    //Calculate midpoint
    int halfLength = length / 2;

    //Get first half
    string firstHalf = idStr.Substring(0, halfLength);

    //Get second half
    string secondHalf = idStr.Substring(halfLength);

    //Check if identical
    return firstHalf == secondHalf && firstHalf[0] != '0'; // Exclude patterns starting with '0'
}
using System;
using System.Collections.Generic;
using System.IO;

namespace AdventOfCode2026
{
    public class Day1
    {
        
        /// <summary>
        /// Solves Day 1.
        /// </summary>
        /// <param name="filename">The file that contains the list of numbers to read.</param>
        public static void Solve(string filename)
        {

            (int, int, int) numbers = MostFreq(filename);
            
            Console.WriteLine($"Most Frequent:\n1: {numbers.Item1}\n2: {numbers.Item2}\n3: {numbers.Item3}");
            Console.WriteLine($"Product = {numbers.Item1 * numbers.Item2 * numbers.Item3}");
            
            
            numbers = LeastFreq(filename);
            
            Console.WriteLine($"Least Frequent:\n1: {numbers.Item1}\n2: {numbers.Item2}\n3: {numbers.Item3}");
            Console.WriteLine($"Product = {numbers.Item1 * numbers.Item2 * numbers.Item3}");

        }
        
        /// <summary>
        /// Reads from a list of numbers and returns the three most frequent given a text file with said list.
        /// </summary>
        /// <param name="filename">The name of the file to read numbers from.</param>
        /// <returns>The three most frequent numbers in the list.</returns>
        /// <remarks>Remarks: O(n), two pass.</remarks>
        private static (int, int, int) MostFreq(string filename)
        {

            (int, int, int) result;
            
            try
            {
                // Create an instance of StreamReader to read from a file.
                // The using statement also closes the StreamReader.
                using (StreamReader sr = new StreamReader(filename))
                {
                    //Create frequency list.
                    var freqList = new Dictionary<int, int>();

                    string line;
                    //Read numbers into freq list.
                    while ((line = sr.ReadLine()) != null)
                    {
                        
                        int number = Convert.ToInt32(line);

                        if (freqList.ContainsKey(number))
                        {
                            freqList[number]++;
                        }
                        else
                        {
                            freqList.Add(number, 1);
                        }
                        
                    }
                    int? first = null;
                    int? second = null;
                    int? third = null;
                    
                    //Obtain 3 most frequent.
                    foreach (KeyValuePair<int, int> entry in freqList)
                    {

                        if (first is null || entry.Value > freqList[first ?? 0])
                        {
                            third = second;
                            second = first;
                            first = entry.Key;

                        }
                        else if (second is null || entry.Value > freqList[second ?? 0])
                        {

                            third = second;
                            second = entry.Key;

                        }
                        else if (third is null || entry.Value > freqList[third ?? 0])
                        {

                            third = entry.Key;

                        }

                    }
                    
                    result = (first.Value, second.Value, third.Value);
                    
                }
            }
            catch (Exception e)
            {
                // Let the user know what went wrong.
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
                result = (0, 0, 0);
            }
            
            return result;
            
        }
        
        /// <summary>
        /// Reads from a list of numbers and returns the three least frequent given a text file with said list.
        /// </summary>
        /// <param name="filename">The name of the file to read numbers from.</param>
        /// <returns>The three least frequent numbers in the list.</returns>
        /// <remarks>Remarks: O(n), 2 pass.</remarks>
        private static (int, int, int) LeastFreq(string filename)
        {

            (int, int, int) result;
            
            try
            {
                
                var freqList = new Dictionary<int, int>();
                
                // Create an instance of StreamReader to read from a file.
                // The using statement also closes the StreamReader.
                using (StreamReader sr = new StreamReader(filename))
                {
                    //Create frequency list.
                    

                    string line;
                    //Read numbers into freq list.
                    while ((line = sr.ReadLine()) != null)
                    {
                        
                        int number = Convert.ToInt32(line);

                        if (freqList.ContainsKey(number))
                        {
                            freqList[number]++;
                        }
                        else
                        {
                            freqList.Add(number, 1);
                        }
                        
                    }
                    
                }
                
                int? first = null;
                int? second = null;
                int? third = null;
                    
                //Obtain 3 most frequent.
                foreach (KeyValuePair<int, int> entry in freqList)
                {

                    if (first is null || entry.Value < freqList[first ?? 0])
                    {
                        third = second;
                        second = first;
                        first = entry.Key;

                    }
                    else if (second is null || entry.Value < freqList[second ?? 0])
                    {

                        third = second;
                        second = entry.Key;

                    }
                    else if (third is null || entry.Value < freqList[third ?? 0])
                    {

                        third = entry.Key;

                    }
                }
                
                result = (first.Value, second.Value, third.Value);
                
            }
            catch (Exception e)
            {
                // Let the user know what went wrong.
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
                result = (0, 0, 0);
            }
            
            return result;
            
        }
        
    }
}
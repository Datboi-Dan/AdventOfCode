using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AdventOfCode2026
{
    public class Day2
    {
        
        /// <summary>
        /// Map of how much each command would move the robot in it's current state.
        /// </summary>
        private static readonly Dictionary<char, int> Distance = new Dictionary<char, int>
        {
            
            { 'r', 6 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },

        };
        
        /// <summary>
        /// Solves Day 2.
        /// </summary>
        /// <param name="filename">The file that contains the robot's path.</param>
        public static void Solve(string filename)
        {

            Console.WriteLine($"Distance traveled: {DistanceTraveled(filename)}");
            Console.WriteLine($"Distance if optimized: {DistanceOptimized(filename)}");

        }

        /// <summary>
        /// Returns how far the robot would travel given a path to follow.
        /// </summary>
        /// <param name="filename">The path the robot would take.</param>
        /// <returns>The distance the robot would travel.</returns>
        /// <remarks>Remarks: O(n), one pass.</remarks>
        private static int DistanceTraveled(string filename)
        {

            int totalDistance = 0;

            using (var sr = new StreamReader(filename))
            {

                int input;
                while((input = sr.Read()) != -1)
                {
                    
                    int currDistance = Distance[(char)input];
                
                    totalDistance += currDistance;

                    foreach (char c in "roygbv") //6 iterations, constant time loop
                    {

                        Distance[c] += Distance[c] <= currDistance ? 6 - currDistance : -currDistance;

                    }
                
                }
                
            }
            
            for (int i = 5; i >= 0; i--) //6 iterations, constant time loop
            {
                
                string roygbv = "roygbv";
                Distance[roygbv[i]] = i + 1;

            }
            
            return totalDistance;

        }

        /// <summary>
        /// Returns how far the robot would travel if the given path was rearranged optimizing for distance.
        /// </summary>
        /// <param name="filename">The path to be optimized.</param>
        /// <returns>The distance the robot would travel if the given path were optimized.</returns>
        /// <remarks>Remarks: O(n), one pass.</remarks>
        private static int DistanceOptimized(string filename)
        {

            int optimizedDistance = 0;
            
            var freq = new Dictionary<char, int>
            {
            
                { 'r', 0 },
                { 'o', 0 },
                { 'y', 0 },
                { 'g', 0 },
                { 'b', 0 },
                { 'v', 0 },

            };

            using (var sr = new StreamReader(filename))
            {

                int input;
                while ((input = sr.Read()) != -1) freq[(char)input]++;
                
            }
            
            string roygbv = "rvbgyo"; //Swapped around cause that's what it would be optimally.
            int lastWaypointVisited = 0;
            for (int i = 0; i < 6; i++)
            {

                if (roygbv[i] == 'r') optimizedDistance += freq[roygbv[i]] * 6;
                else if (freq[roygbv[i]] > 0)
                {

                    optimizedDistance += 6 - i + lastWaypointVisited;
                    freq[roygbv[i]]--;
                    optimizedDistance += freq[roygbv[i]] * 6;
                    lastWaypointVisited = i;
                    
                }
                
            }
            
            return optimizedDistance;
            
        }

    }
}
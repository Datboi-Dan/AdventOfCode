using System;
using System.Collections.Generic;
using System.IO;

namespace AdventOfCode2026
{
    public class Day3
    {
        
        /// <summary>
        /// Solves Day 3.
        /// </summary>
        /// <param name="filename">The file that contains the map of all the trees.</param>
        public static void Solve(string filename)
        {

            var grid = File.ReadAllLines(filename);
            
            Console.WriteLine($"Number of Squares: {Squares(grid)}");
            
            Console.WriteLine($"Number of Rotated Squares: {RotatedSquares(grid)}");

            

        }

        /// <summary>
        /// Finds the number of squares contained within a grid.
        /// </summary>
        /// <param name="grid">The a list of strings representing a grid.</param>
        /// <returns>The number of squares contained within the grid.</returns>
        /// <remarks>Remarks: O(n * m * min(n, m)) , where the grid has dimensions n * m.</remarks>
        private static int Squares(string[] grid)
        {

            int squareCount = 0;
            
            for (int i = 0; i < grid.Length; i++)
            {

                for (int j = 0; j < grid[i].Length; j++)
                {

                    if (grid[i][j] == '#')
                    {

                        for (int k = 1; j + k < grid[i].Length && i + k < grid.Length; k++)
                        {

                            if (grid[i + k][j + k] == '#' &&  grid[i][j + k] == '#' && grid[i + k][j] == '#')
                            {
                                
                                squareCount++;
                                
                            }
                            
                        }
                        
                    }
                    
                }
                
            }
            
            return squareCount;
            
        }
        
        /// <summary>
        /// Finds the number of squares contained within a grid, including rotated squares.
        /// </summary>
        /// <param name="grid">The a list of strings representing a grid.</param>
        /// <returns>The number of squares contained within the grid, including rotated squares.</returns>
        /// <remarks>Remarks: O(n * m * min(n, m)^2), where the grid has dimensions n * m.</remarks>
        private static int RotatedSquares(string[] grid)
        {

            int squareCount = 0;
            
            for (int i = 0; i < grid.Length; i++)
            {

                for (int j = 0; j < grid[i].Length; j++)
                {

                    if (grid[i][j] == '#')
                    {

                        for (int k = 1; j + k < grid[i].Length && i + k < grid.Length; k++)
                        {
                            
                            //Rotation
                            for (int r = 0; j - r >= 0 && r + i + k < grid.Length; r++)
                            {
                        
                                if (grid[i + k + r][j + k - r] == '#' &&  grid[i + r][j + k] == '#' && grid[i + k][j - r] == '#')
                                {
                                
                                    squareCount++;
                                
                                }
                        
                            }
                            
                        }
                        
                    }
                    
                }
                
            }

            return squareCount;
            
        }
        
    }
}
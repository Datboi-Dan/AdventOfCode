using System;
using System.Collections.Generic;
using System.IO;
using System.Text;


namespace AdventOfCode2026
{
    public class Day5
    {
        
        /// <summary>
        /// Solves Day 5.
        /// </summary>
        /// <param name="filename">The file that contains the buttons you are allowed to press.</param>
        public static void Solve(string filename)
        {
            
            List<string> buttons = new List<string>();
            
            using (var sr = new StreamReader(filename))
            {
                
                var sb = new StringBuilder();
                int input;

                while ((input = sr.Read()) != -1)
                {

                    if (input == ']')
                    {

                        buttons.Add(sb.ToString());
                        sb.Clear();
                            
                    }
                    else if (input != ' ' && input != '[') sb.Append((char)input);

                }
                
                //Reachable in 3
                HashSet<int> reachableNums = ReachableIn3(buttons.ToArray());
                Console.WriteLine($"Found {reachableNums.Count} reachable buttons in 3:");
                int i = 1;
                int sum = 0;
                
                //Record each number and print sum in one loop.
                foreach (int num in reachableNums)
                {
                    
                    if (i++ < reachableNums.Count) Console.Write($"{num}, ");
                    else Console.WriteLine($"{num}");
                    
                    sum += num;
                    
                }
                
                Console.WriteLine($"Sum: {sum}");
                
                //Reachable
                reachableNums = Reachable(buttons.ToArray());
                Console.WriteLine($"Found {reachableNums.Count} reachable buttons:");
                i = 1;
                sum = 0;
                
                //Record each number and print sum in one loop.
                foreach (int num in reachableNums)
                {
                    
                    if (i++ < reachableNums.Count) Console.Write($"{num}, ");
                    else Console.WriteLine($"{num}");
                    
                    sum += num;
                    
                }
                
                Console.WriteLine($"Sum: {sum}");
                
            }
            
            
        }

        /// <summary>
        /// Finds all numbers reachable in 3 button presses given a list of buttons.
        /// </summary>
        /// <param name="buttons">The list of buttons that can be pressed.</param>
        /// <returns>The set of all numbers reachable in 3 presses given the buttons that can be pressed.</returns>
        /// <remarks>O(n^3) where n is the number of buttons.</remarks>
        private static HashSet<int> ReachableIn3(string[] buttons)
        {

            //Store the stuff we found so that we don't recompute another subtree for it. Start with 0.
            HashSet<int> reachable = new HashSet<int> {0};
            Queue<(int, int)> queue = new Queue<(int, int)> (new [] {(0, 0)});
            
            while (queue.Count > 0)
            {
                
                foreach (var button in buttons)
                {
                    int res = queue.Peek().Item1;
                
                    switch (button[0])
                    {
                    
                        case '*':
                            res *= Convert.ToInt32(button.Substring(1));
                            break;
                        case '/':
                            res /= Convert.ToInt32(button.Substring(1));
                            break;
                        case 'o':
                            //Yes I'm lazy and don't want to write another method to convert to octal.
                            res = Convert.ToInt32(Convert.ToString(res, 8));
                            break;
                        case 'b':
                            res /= 10;
                            break;
                        default:
                            int index;
                            if ((index = button.IndexOf('-')) == -1) res = res * (int)(Math.Pow(10, button.Length)) + Convert.ToInt32(button);
                            else
                            {
                                
                                string from = button.Substring(0, index);
                                string to = button.Substring(index + 2);
                                
                                res = Convert.ToInt32(Convert.ToString(res).Replace(from, to));

                            }

                            break;
                    
                    }

                    //Add res to set if we haven't seen res before.
                    if (!reachable.Contains(res))
                    {
                        
                        //Add res to queue only if we are examining outputs for a node at height 2.
                        if (queue.Peek().Item2 < 2 ) queue.Enqueue((res, queue.Peek().Item2 + 1));
                        
                        reachable.Add(res);
                        
                    }
                
                }
                
                queue.Dequeue();
                
            }

            return reachable;

        }
        
        /// <summary>
        /// Finds all numbers reachable given a list of buttons. Only can display 4 digits at once.
        /// </summary>
        /// <param name="buttons">The list of buttons that can be pressed.</param>
        /// <returns>The set of all numbers less than 4 digits reachable given the buttons that can be pressed.</returns>
        /// <remarks>O(n^k) where n is the number of buttons and k is the greatest number of presses required to reach a number.</remarks>
        
        private static HashSet<int> Reachable(string[] buttons)
        {

            //Store the stuff we found so that we don't recompute another subtree for it. Start with 0.
            HashSet<int> reachable = new HashSet<int> {0};
            Queue<int> queue = new Queue<int> (new [] {0});
            
            while (queue.Count > 0)
            {
                
                foreach (var button in buttons)
                {
                    
                    int res = queue.Dequeue();
                
                    switch (button[0])
                    {
                    
                        case '*':
                            res *= Convert.ToInt32(button.Substring(1));
                            break;
                        case '/':
                            res /= Convert.ToInt32(button.Substring(1));
                            break;
                        case 'o':
                            //Yes I'm lazy and don't want to write another method to convert to octal.
                            res = Convert.ToInt32(Convert.ToString(res, 8));
                            break;
                        case 'b':
                            res /= 10;
                            break;
                        default:
                            int index;
                            if ((index = button.IndexOf('-')) == -1) res = res * (int)(Math.Pow(10, button.Length)) + Convert.ToInt32(button);
                            else
                            {
                                
                                string from = button.Substring(0, index);
                                string to = button.Substring(index + 2);
                                
                                res = Convert.ToInt32(Convert.ToString(res).Replace(from, to));

                            }

                            break;
                    
                    }

                    //Add res to set if we haven't seen res before.
                    if (res <= 9999 && !reachable.Contains(res))
                    {
                        
                        queue.Enqueue(res);
                        reachable.Add(res);
                        
                    }
                
                }
                
                queue.Dequeue();
                
            }

            return reachable;

        }
        
    }
    
    
    
}
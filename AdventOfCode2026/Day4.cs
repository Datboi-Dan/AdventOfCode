using System;
using System.IO;
using System.Text;

namespace AdventOfCode2026
{
    public class Day4
    {
        
        /// <summary>
        /// Solves Day 4.
        /// </summary>
        /// <param name="filename">The file that contains the robot's path.</param>
        public static void Solve(string filename)
        {

            Console.WriteLine($"Number of instructions: {SeparatedCount(filename)}");
            Console.WriteLine($"Number of instructions with merged barcode: {MergedCount(filename)}");
            
        }

        /// <summary>
        /// Returns the fewest total number of instructions to reprint each separate barcode in a list.
        /// </summary>
        /// <param name="filename">The file that contains the list of barcodes.</param>
        /// <returns>The minimum number of instructions required to reprint the barcodes.</returns>
        /// <remarks>O(n^2 * m) where n is the length of the longest barcode and m is the number of barcodes.</remarks>
        private static int SeparatedCount(string filename)
        {

            var instructionCount = 0;

            using (StreamReader sr = new StreamReader(filename))
            {

                string barcode;
                while ((barcode = sr.ReadLine()) != null)
                {
                    
                    //Ignore empty barcodes.
                    if (barcode.Length == 0) continue;
                    
                    char[] instruction = barcode.Substring(0, 1).ToCharArray();
                    
                    //Start with instruction size one and increase until a valid instruction is found.
                    do
                    {
                        
                        bool validInstruction = false;

                        //Check instruction
                        for (var i = instruction.Length; i < barcode.Length; i++)
                        {
                            
                            //Ignore if ? in barcode.
                            if (barcode[i] == '?') ;
                            //Set instruction's ? to barcode char.
                            else if (instruction[i % instruction.Length] == '?')
                                instruction[i % instruction.Length] = barcode[i];
                            //Invalid instruction if not matching.
                            else if (barcode[i] != instruction[i % instruction.Length]) break;
                            
                            //If end of barcode reached, instruction is valid.
                            if (i == barcode.Length - 1) validInstruction = true;

                        }
                        
                        //Exit loop if valid.
                        if (validInstruction) break;
                        
                        //Increase instruction size otherwise.
                        instruction = barcode.Substring(0, instruction.Length + 1).ToCharArray();

                    }
                    //Keep going until instruction size matches barcode size or a shorter instruction is found beforehand.
                    while (instruction.Length < barcode.Length);
                    
                    //Add this barcode instruction's length to total instruction count.
                    instructionCount += instruction.Length;
                    
                }
                
                
            }
            
            return instructionCount;

        }
        
        /// <summary>
        /// Returns the fewest total number of instructions to reprint barcodes in a list merged into one.
        /// </summary>
        /// <param name="filename">The file that contains the list of barcodes.</param>
        /// <returns>The minimum number of instructions required to reprint the merged barcode.</returns>
        /// <remarks>O(n^2) where n is the length of the merged barcode.</remarks>
        private static int MergedCount(string filename)
        {
            
            string barcode;
            
            //Merge barcodes.
            using (StreamReader sr = new StreamReader(filename))
            {

                
                StringBuilder sb = new StringBuilder();
                
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    
                    //Ignore empty lines.
                    if (line.Length == 0) continue;
                    
                    sb.Append(line);
                    
                    
                }
                
                barcode = sb.ToString();
                
                
            }
            
            //Initial instruction.
            char[] instruction = barcode.Substring(0, 1).ToCharArray();
                    
            //Start with instruction size one and increase until a valid instruction is found.
            do
            {
                        
                bool validInstruction = false;

                //Check instruction
                for (var i = instruction.Length; i < barcode.Length; i++)
                {
                            
                    //Ignore if ? in barcode.
                    if (barcode[i] == '?') ;
                    //Set instruction's ? to barcode char.
                    else if (instruction[i % instruction.Length] == '?')
                        instruction[i % instruction.Length] = barcode[i];
                    //Invalid instruction if not matching.
                    else if (barcode[i] != instruction[i % instruction.Length]) break;
                            
                    //If end of barcode reached, instruction is valid.
                    if (i == barcode.Length - 1) validInstruction = true;

                }
                        
                //Exit loop if valid.
                if (validInstruction) break;
                        
                //Increase instruction size otherwise.
                instruction = barcode.Substring(0, instruction.Length + 1).ToCharArray();

            }
            //Keep going until instruction size matches barcode size or a shorter instruction is found beforehand.
            while (instruction.Length < barcode.Length);
                    
            //Add this barcode instruction's length to total instruction count.
            return instruction.Length;

        }
        
    }
}
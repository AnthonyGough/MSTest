using System;

namespace CalculatorApp;

    /// <summary>
    /// A simple calculator class that provides basic arithmetic operations: addition, subtraction, multiplication, and division.
    /// </summary>

    public class Calculator
    {
        public Calculator()
        {
        }
        
        /// <summary>
        /// Adds two integer values and returns the result.
        /// </summary>
        /// <param name="valueOne">The first value.</param>
        /// <param name="valueTwo">The second value.</param>
        /// <returns>The sum of the two values.</returns>
        public int Add(int valueOne, int valueTwo)
        {
            checked
        {
            return valueOne + valueTwo;
        }
            
        }

        /// <summary>
        /// Subtracts the second integer value from the first and returns the result.
        /// </summary>
        /// <param name="valueOne">The first value.</param>
        /// <param name="valueTwo">The second value.</param>
        /// <returns>The difference of the two values.</returns>
        public int Subtract(int valueOne, int valueTwo)
        {
            checked{
                return valueOne - valueTwo;
            }
        }

        /// <summary>
        /// Multiplies two integer values and returns the result.
        /// </summary>
        /// <param name="valueOne">The first value.</param>
        /// <param name="valueTwo">The second value.</param>
        /// <returns>The product of the two values.</returns>
        public int Multiply(int valueOne, int valueTwo)
        {
            checked{
                return valueOne * valueTwo;
            }
        }

        /// <summary>
        /// Divides the first integer value by the second and returns the result.
        /// </summary>
        /// <param name="valueOne">The first value.</param>
        /// <param name="valueTwo">The second value.</param>
        /// <returns>The quotient of the two values.</returns>
        public int Divide(int valueOne, int valueTwo)
        {
                                    
            return valueOne / valueTwo;                             
             
        }
    }   


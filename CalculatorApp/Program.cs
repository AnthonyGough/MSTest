namespace CalculatorApp;

class Program
{
    const string PROMPT_FIRST_VALUE = "Enter the first value - ";
    const string PROMPT_SECOND_VALUE = "Enter the second value - ";
    const string PROMPT_OPERATION = "Enter the operation\n1. Add\n2. Subtract\n3. Multiply\n4. Divide\n5. Exit\nEnter Your choice - ";
    const string RESULT = "\nThe result of ({0} {1} {2}) is {3}\n";
    const string ERROR_DIVIDE_BY_ZERO = "Error: Division by zero is not allowed.";
    const string ERROR_INVALID_INPUT = "Invalid input. Please enter an integer value between {0} and {1}.";  
    const string REPEAT_PROMPT = "Do you want to perform another calculation? (Y/y to continue) - ";

    const string ERROR_NON_INTEGER_INPUT = "Invalid input. Please enter an integer value.";

    const string ERROR_UNSPECIFIED_ERROR = "An unspecified error occurred.";
    const string WELCOME_MESSAGE = "*****************************\nWelcome to the Calculator App!\n*****************************\n";
    const string END_APPLICATION_MESSAGE = "\n******************************\nThank you for using the Calculator App. Goodbye!\n******************************\n";
    const int EXIT = 5;
    const int LOWEST_MENU_CHOICE = 1;
    static readonly string[] OPERATIONS = ["+", "-", "*", "/"];
   
    private Calculator? calculator;
    /// <summary>
    /// ENTRY POINT of the application. Displays a welcome message and initializes the calculator before 
    /// starting the main application loop.
    /// </summary>
    /// <param name="args">Command-line arguments - Not used</param>
    static void Main(string[] args)
    {
        DisplayNarration(WELCOME_MESSAGE);
        
        Program program = new Program();
        program.calculator = new Calculator();
        program.run();
        DisplayNarration(END_APPLICATION_MESSAGE);
    }

    /// <summary>
    /// Main application loop that continues to prompt the user for input until they choose to exit. 
    /// Handles main flow of user input, calculations, and displaying results 
    /// </summary>
    private void run()
    {
        bool keepRunning = true;
        while (keepRunning)
        {
            int valueOne = GetValidInt(PROMPT_FIRST_VALUE, int.MinValue, int.MaxValue);
            int valueTwo = GetValidInt(PROMPT_SECOND_VALUE, int.MinValue, int.MaxValue);
            int operationChoice = GetValidInt(PROMPT_OPERATION, LOWEST_MENU_CHOICE, EXIT);

            if (operationChoice == EXIT)
            {
                DisplayNarration("Exiting the Calculator App. Goodbye!");
                keepRunning = false;
            } 
            else
            {
                try {
                    double result = PerformOperation(valueOne, valueTwo, OPERATIONS[operationChoice - 1]);
                   
                   
                    DisplayNarration(String.Format(RESULT, valueOne, OPERATIONS[operationChoice - 1], valueTwo, result));
                    keepRunning = RepeatCalculation();
                    }
                 catch (DivideByZeroException)
                {
                    DisplayNarration("\n" + ERROR_DIVIDE_BY_ZERO + "\n\n");
                } catch (OverflowException)
                {
                    DisplayNarration("\n Cannot calculate values less than " + int.MinValue + " or greater than " + int.MaxValue + "\n\n");
                }
            }
        }
    }


    
    /// <summary>
    /// Prompts the user for an integer input within specified bounds.
    /// </summary>
    /// <param name="prompt">The prompt message to display.</param>
    /// <param name="lowerBound">The lower bound of the valid range.</param>
    /// <param name="upperBound">The upper bound of the valid range.</param>
    /// <returns>The valid integer input from the user.</returns>
     private int GetValidInt(string prompt, int lowerBound, int upperBound)
    {
        int value;
        while (true)
        {
           DisplayNarration(prompt);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                if (value >= lowerBound && value <= upperBound)
                {       
                    return value;
                } else
                {
                    DisplayNarrationWithValues(ERROR_INVALID_INPUT, lowerBound, upperBound);
                }
                
            }  else
            {
               DisplayNarrationWithValues(ERROR_INVALID_INPUT, lowerBound, upperBound);
            }            
           
        }
    }

    /// <summary>
    /// Performs the specified operation on the two input values using the Calculator class.
    /// </summary>
    /// <param name="valueOne">The first value.</param>
    /// <param name="valueTwo">The second value.</param>
    /// <param name="operation">The operation to perform.</param>
    /// <returns>The result of the operation.</returns>
    private double PerformOperation(int valueOne, int valueTwo, string operation)
    {
        while (true) {
            switch (operation)
            {
                case "+":
                    return calculator.Add(valueOne, valueTwo);
                case "-":
                    return calculator.Subtract(valueOne, valueTwo);
                case "*":
                    return calculator.Multiply(valueOne, valueTwo);
                case "/":
                   return calculator.Divide(valueOne, valueTwo);                   
                  
                default:
                    DisplayNarration(ERROR_UNSPECIFIED_ERROR);
                    break;
            }
        } 
    }

    /// <summary>
    /// Prompts the user to decide whether to perform another calculation. R
    /// </summary>
    /// <returns>eturns true if the user wants to continue, false otherwise.</returns>
    private static bool RepeatCalculation()
    {
        DisplayNarration(REPEAT_PROMPT);
        string? input = Console.ReadLine();

        return input != null && input.Trim().ToLower() == "y";
    }

    /// <summary>
    /// Displays a narration message to the user.
    /// </summary>
    /// <param name="narration">The message to display.</param>
    private static void DisplayNarration(string narration)
    {
        Console.Write(narration);
    }

    /// <summary>
    /// Displays a narration message with formatted values to the user.
    /// </summary>
    /// <param name="narration">The message to display.</param>
    /// <param name="lowerBound">The lower bound of the valid range.</param>
    /// <param name="upperBound">The upper bound of the valid range.</param>
    private static void DisplayNarrationWithValues(string narration, int lowerBound, int upperBound)
    {
        Console.WriteLine(string.Format(narration, lowerBound, upperBound));
    }

   
}

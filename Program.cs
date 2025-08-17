namespace Project1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Step 1: Generate a random number less than 10
            Random random = new Random();
            int randomNumber = random.Next(10);
            bool gameShouldContinue = true;

            // Step 2: Repeat the guessing process until the user provides an invalid input or guesses correctly
            while (gameShouldContinue)
            {
                // Step 3: Ask the user to guesss a number between 0 and 9
                Console.Write("Guess a number between 0 and 9: ");

                // Step 4: Accept the user's input. The value will be read in as a string
                string userInput = Console.ReadLine() ?? "";

                // Step 5: Convert the input into an int
                int userInputAsInt = 0;
                bool successfulParse = int.TryParse(userInput, out userInputAsInt);

                // TODO Step 6: Decide if the game should continue. If the user entered something that cannot be successfully
                // converted into an int, the game will end. Display the message "Invalid input, GAME OVER". And set the
                // variable gameShouldContinue to false.

                // TODO Step 7: Decide if the user won the game. The user won the game if the number they guessed is equal
                // to the random number generated above. If it is, display the message "Your guess was correct", and set
                // the variable gameShouldContinue to false.
                // If the guess was too high, display the message "Your guess was too high". If the guess was too low,
                // display the message "Your guess was too low".
            }

            // Step 8: Display the generated random number
            Console.WriteLine($"The random number was {randomNumber}");


        }
    }
}
Console.WriteLine("🈲 Secret Word Guessing Game 😌");

// 1. Secret Word Selection 🈷️
List<string> guessWords =
[
    "midi",
    "daw",
    "engineer",
    "audio",
    "interface",
    "plugin",
    "equalizer",
    "compressor",
    "tracking",
    "saturation",
];
var rand = new Random();
int randomNumber = rand.Next(0, guessWords.Count);

// Console.WriteLine(randomNumber);

var randomWord = guessWords[randomNumber];

// Console.WriteLine(randomWord);

List<char> randomWordChar = new List<char>();

// convert string to List<char>
foreach (char c in randomWord)
{
    randomWordChar.Add(c);
    // Console.WriteLine(c);
}

// Console.WriteLine(string.Join("", randomWordChar));
var randomWordTotaled = string.Join("", randomWordChar);

// 2. Guess Tracking 🛤️
List<char> correctGuesses = [];
List<char> incorrectGuesses = [];

int guessLimit = 7;
int incorrectGuessCount = 0;

// 3. Game Loop! 🔁

while (correctGuesses.Count < randomWordChar.Distinct().Count() && incorrectGuessCount < guessLimit)
// 4. Inside the Game Loop ➰
{
    // display game state

    {
        Console.WriteLine($"Incorrect Guesses: {incorrectGuessCount}/{guessLimit}");
        Console.WriteLine($"Incorrect Letters: {string.Join("", incorrectGuesses)}");
    }
    // get player guess
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Type your guess:");
    Console.ResetColor();
    var playerGuess = Console.ReadLine();
    if (string.IsNullOrEmpty(playerGuess) || playerGuess.Length > 1)
    {
        Console.WriteLine("Error, type 1 letter please.");
        continue;
    }
    char playerGuessChar = char.ToLower(playerGuess[0]);
    // Console.WriteLine(playerGuessChar);

    // check guess
    // was it already used?
    if (correctGuesses.Contains(playerGuessChar) || incorrectGuesses.Contains(playerGuessChar))
    {
        Console.WriteLine("You already guessed that letter!");
        continue;
    }
    // is it correct?
    if (randomWordChar.Contains(playerGuessChar))
    {
        correctGuesses.Add(playerGuessChar);
        Console.WriteLine($"Correct guess! '{playerGuessChar}' is in the word.");
    }
    // it is incorrect?
    else
    {
        incorrectGuesses.Add(playerGuessChar);
        incorrectGuessCount++;
        Console.WriteLine($"Sorry, '{playerGuessChar}' is not in the word.");
    }
}

// 5. Game End Conditions

Console.WriteLine();
if (correctGuesses.Count >= randomWordChar.Distinct().Count())
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"🎉 Congratulations! You guessed the secret word: {randomWord}!!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("💀 Game Over! You ran out of guesses.");
    Console.WriteLine($"The secret word was: {randomWord}");
}
Console.ResetColor();

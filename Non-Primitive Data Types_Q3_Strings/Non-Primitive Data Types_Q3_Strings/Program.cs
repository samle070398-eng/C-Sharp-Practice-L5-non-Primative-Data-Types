
// Part 1: Create a program so that it concatenates three strings and then outputs the result in uppercase.
string str1 = "Hello";
string str2 = "World";
string str3 = "Program";
string concatenatedUpper = str1 + " " + str2 + " " + str3;
Console.WriteLine("Part 1: " + concatenatedUpper.ToUpper());
Console.WriteLine();

// Part 2: Create a program so that it concatenates three strings and then outputs the result in lowercase.
string concatenatedLower = str1 + " " + str2 + " " + str3;
Console.WriteLine("Part 2: " + concatenatedLower.ToLower());
Console.WriteLine();

// Part 3: Write a program to find the length of a string.
string sampleString = "Hello World!";
Console.WriteLine($"Part 3: Length of '{sampleString}' is: {sampleString.Length}");
Console.WriteLine();

// Part 4: Write a program to find the index of a character in a string.
char charToFind = 'o';
int index = sampleString.IndexOf(charToFind);
Console.WriteLine($"Part 4: Index of '{charToFind}' in '{sampleString}' is: {index}");
Console.WriteLine();

// Part 5: Write a program to find the index of a character in a string starting from a specified position.
int startPosition = 5;
int indexFromPosition = sampleString.IndexOf(charToFind, startPosition);
Console.WriteLine($"Part 5: Index of '{charToFind}' starting from position {startPosition} is: {indexFromPosition}");
Console.WriteLine();

// Part 6: Write a program to count the occurrences of a specific character in a string.
int count = sampleString.Count(c => c == charToFind);
Console.WriteLine($"Part 6: Occurrences of '{charToFind}' in '{sampleString}': {count}");
Console.WriteLine();

// Part 7: Write a program to replace a character in a string with another character.
string replaced = sampleString.Replace('o', 'x');
Console.WriteLine($"Part 7: Replace 'o' with 'x': {replaced}");
Console.WriteLine();

// Part 8: Write a program to remove a character from a string.
string removed = sampleString.Remove(5, 1);
Console.WriteLine($"Part 8: Remove character at index 5: {removed}");
Console.WriteLine();

// Part 9: Write a program to replace all occurrences of a specific character in a string with another character.
string replacedAll = sampleString.Replace('l', 'L');
Console.WriteLine($"Part 9: Replace all 'l' with 'L': {replacedAll}");
Console.WriteLine();

// Part 10: Write a program to extract a substring from a string.
string substring = sampleString.Substring(0, 5);
Console.WriteLine($"Part 10: Substring from index 0, length 5: {substring}");
Console.WriteLine();

// Part 11: Write a program to extract a substring from a string starting from a specified position.
string substringFromPos = sampleString.Substring(6);
Console.WriteLine($"Part 11: Substring from index 6 to end: {substringFromPos}");
Console.WriteLine();

// Part 12: Write a program to remove leading and trailing whitespace from a string.
string stringWithSpaces = "   Hello World!   ";
string trimmed = stringWithSpaces.Trim();
Console.WriteLine($"Part 12: Before trim: '{stringWithSpaces}'");
Console.WriteLine($"After trim: '{trimmed}'");
Console.WriteLine();

// Part 13: Write a program to parse a string to a number.
string numberString = "123";
int parsedNumber = int.Parse(numberString);
Console.WriteLine($"Part 13: Parsed string '{numberString}' to number: {parsedNumber}");
Console.WriteLine();

// Part 14: Write a program to convert a number to a string.
int number = 456;
string numberAsString = number.ToString();
Console.WriteLine($"Part 14: Converted number {number} to string: '{numberAsString}'");
Console.WriteLine();

Console.WriteLine("=====================================================================================");
Console.WriteLine();

// Part 1: Personalized event invitations
string recipientName = "Alice";
DateTime eventDate = new DateTime(2025, 1, 15);
TimeSpan eventTime = new TimeSpan(9, 0, 0);
Console.WriteLine("Part 1:");
Console.WriteLine("Hello, {0}! You're invited to our team outing on {1:MMMM dd, yyyy}. The event starts at {2:hh\\:mm}.",
                  recipientName, eventDate, eventTime);
Console.WriteLine();

// Part 2: Order confirmation emails
string customerName = "John Doe";
string orderId = "123456";
string purchaseDetails = "2 x T-shirts, 3 x Jeans";
Console.WriteLine("Part 2:");
Console.WriteLine("Dear {0}, your order (ID: {1}) has been confirmed. You've purchased: {2}.",
                  customerName, orderId, purchaseDetails);
Console.WriteLine();

// Part 3: Task reminder messages
string taskName = "Complete Project Proposal";
DateTime dueDate = new DateTime(2025, 5, 10);
string priorityLevel = "High";
Console.WriteLine("Part 3:");
Console.WriteLine("Reminder: {0} is due on {1:MMMM dd, yyyy}. Priority: {2}.",
                  taskName, dueDate, priorityLevel);
Console.WriteLine();

// Part 4: Event reminder notifications
string eventTitle = "Team Meeting";
string location = "Conference Room A";
string startTime = "10:00 AM";
Console.WriteLine("Part 4:");
Console.WriteLine("Reminder: {0} at {1} starts at {2}.",
                  eventTitle, location, startTime);
Console.WriteLine();

// Part 5: Flight departure notifications
string flightNumber = "ABC123";
string departureAirport = "JFK International Airport";
string scheduledTime = "08:30 AM";
Console.WriteLine("Part 5:");
Console.WriteLine("Flight {0} departing from {1} is scheduled for {2}.",
                  flightNumber, departureAirport, scheduledTime);
Console.WriteLine();

// Part 6: Personalized greeting message
Console.WriteLine("Part 6:");
Console.Write("Enter your name: ");
string? userName = Console.ReadLine();
Console.WriteLine($"Hello, {userName ?? "Guest"}! Welcome to our messaging app.");
Console.WriteLine();

// Part 7: Custom badges for fantasy event
Console.WriteLine("Part 7:");
Console.Write("Enter character's name: ");
string? characterName = Console.ReadLine();
Console.Write("Enter character's class: ");
string? characterClass = Console.ReadLine();
Console.WriteLine($"Custom Badge: {(characterName ?? "Unknown")} the {(characterClass ?? "Adventurer")}");
Console.WriteLine();

// Part 8: Song duration formatting
Console.WriteLine("Part 8:");
Console.Write("Enter the song's duration in seconds: ");
string? secondsInput = Console.ReadLine();
if (int.TryParse(secondsInput, out int totalSeconds))
{
    int minutes = totalSeconds / 60;
    int seconds = totalSeconds % 60;
    Console.WriteLine($"Song Duration: {minutes} minutes {seconds} seconds");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid number.");
}
Console.WriteLine();

// Part 9: Recipe serving size formatting
Console.WriteLine("Part 9:");
Console.Write("Enter the number of servings: ");
string? servingsInput = Console.ReadLine();
if (int.TryParse(servingsInput, out int servings))
{
    Console.WriteLine($"Serving Size: {servings,5}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid number.");
}
Console.WriteLine();

// Part 10: Account balance formatting
Console.WriteLine("Part 10:");
Console.Write("Enter the account balance: ");
string? balanceInput = Console.ReadLine();
if (decimal.TryParse(balanceInput, out decimal balance))
{
    Console.WriteLine($"Account Balance: {balance,10:F2}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid decimal number.");
}
Console.WriteLine();

// Part 11: Discounted ticket price formatting
Console.WriteLine("Part 11:");
Console.Write("Enter the ticket price: ");
string? priceInput = Console.ReadLine();
Console.Write("Enter the discount percentage: ");
string? discountInput = Console.ReadLine();

if (decimal.TryParse(priceInput, out decimal ticketPrice) &&
    decimal.TryParse(discountInput, out decimal discountPercent))
{
    decimal discountedPrice = ticketPrice * (1 - discountPercent / 100);
    Console.WriteLine($"Discounted Price: {discountedPrice,10:F2}");
}
else
{
    Console.WriteLine("Invalid input. Please enter valid numbers.");
}
Console.WriteLine();

// Part 12: Player score formatting
Console.WriteLine("Part 12:");
Console.Write("Enter the player's score: ");
string? scoreInput = Console.ReadLine();
if (int.TryParse(scoreInput, out int playerScore))
{
    Console.WriteLine($"Player's Score: {playerScore,8}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid number.");
}
Console.WriteLine();

// Part 13: Average value formatting
Console.WriteLine("Part 13:");
Console.Write("Enter a series of numbers separated by spaces: ");
string? numberSeries = Console.ReadLine();
if (!string.IsNullOrWhiteSpace(numberSeries))
{
    string[] numberStrings = numberSeries.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    double[] numbers = numberStrings.Select(s => double.TryParse(s, out double num) ? num : 0).ToArray();
    if (numbers.Length > 0)
    {
        double averageValue = numbers.Average();
        Console.WriteLine($"Average Value: {averageValue,10:F2}");
    }
    else
    {
        Console.WriteLine("No valid numbers entered.");
    }
}
else
{
    Console.WriteLine("No input received.");
}
Console.WriteLine();

// Part 14: Average temperature formatting
Console.WriteLine("Part 14:");
Console.Write("Enter temperatures for 3 days separated by spaces: ");
string? temperatureSeries = Console.ReadLine();
if (!string.IsNullOrWhiteSpace(temperatureSeries))
{
    string[] tempStrings = temperatureSeries.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    double[] temperatures = tempStrings.Select(s => double.TryParse(s, out double temp) ? temp : 0).ToArray();
    if (temperatures.Length >= 3)
    {
        double avgTemperature = temperatures.Take(3).Average();
        Console.WriteLine($"Average Temperature: {avgTemperature,10:F1}");
    }
    else
    {
        Console.WriteLine("Please enter at least 3 temperatures.");
    }
}
else
{
    Console.WriteLine("No input received.");
}
Console.WriteLine();

// Part 15: Step count formatting
Console.WriteLine("Part 15:");
Console.Write("Enter the steps taken: ");
string? stepsInput = Console.ReadLine();
if (int.TryParse(stepsInput, out int steps))
{
    Console.WriteLine($"Step Count: {steps,6}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid number.");
}
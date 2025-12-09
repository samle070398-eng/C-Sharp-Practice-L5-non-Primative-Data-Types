using System;

// Question 1: Weekday Enumeration
// Define an enum named "Weekday" to represent the days of the week (Monday to Sunday) in English.
public enum Weekday
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

// Question 2: Enemy State Enumeration
// Define an enum named "EnemyState" to represent the states of an enemy in a game (Idle, Patrol, Attack).
public enum EnemyState
{
    Idle,
    Patrol,
    Attack,
    Chase,
    Flee,
    Dead
}

// Question 3: Flight Status Enumeration
// Define an enum named "FlightStatus" to represent the status of a character's flight in a 2D platformer game (Ascending, Descending, Stationary).
public enum FlightStatus
{
    Ascending,
    Descending,
    Stationary,
    Gliding,
    Diving
}

// Question 4: Title Rank Enumeration
// Define an enum named "TitleRank" to represent possible ranks or titles (Beginner, Intermediate, Advanced) in English.
public enum TitleRank
{
    Beginner,
    Intermediate,
    Advanced,
    Expert,
    Master,
    Grandmaster
}

// Question 5: Player Movement Enumeration
// Define an enum named "PlayerMovement" to represent the movement states of a player in a game (Idle, Walk, Run).
public enum PlayerMovement
{
    Idle,
    Walk,
    Run,
    Sprint,
    Jump,
    Crouch,
    Prone
}

// Question 6: Accessing Enum Data
// Write a C# program to access the enum data representing the days of the week.
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Question 6: Accessing Enum Data ===");
        Console.WriteLine();

        // Using the Weekday enum
        Console.WriteLine("Days of the Week:");
        Console.WriteLine($"Monday: {(int)Weekday.Monday}");
        Console.WriteLine($"Tuesday: {(int)Weekday.Tuesday}");
        Console.WriteLine($"Wednesday: {(int)Weekday.Wednesday}");
        Console.WriteLine($"Thursday: {(int)Weekday.Thursday}");
        Console.WriteLine($"Friday: {(int)Weekday.Friday}");
        Console.WriteLine($"Saturday: {(int)Weekday.Saturday}");
        Console.WriteLine($"Sunday: {(int)Weekday.Sunday}");
        Console.WriteLine();

        // Example: Get current day
        Weekday today = Weekday.Wednesday;
        Console.WriteLine($"Today is: {today} (Day number: {(int)today + 1})");
        Console.WriteLine();

        // Using the EnemyState enum
        Console.WriteLine("=== Enemy States ===");
        EnemyState currentEnemyState = EnemyState.Patrol;
        Console.WriteLine($"Current enemy state: {currentEnemyState}");

        // Change enemy state
        currentEnemyState = EnemyState.Attack;
        Console.WriteLine($"Enemy detected player! State changed to: {currentEnemyState}");
        Console.WriteLine();

        // Using the FlightStatus enum
        Console.WriteLine("=== Flight Status ===");
        FlightStatus flightStatus = FlightStatus.Ascending;
        Console.WriteLine($"Current flight status: {flightStatus}");

        // Simulate flight changes
        flightStatus = FlightStatus.Stationary;
        Console.WriteLine($"Character stopped ascending. Status: {flightStatus}");

        flightStatus = FlightStatus.Descending;
        Console.WriteLine($"Character started descending. Status: {flightStatus}");
        Console.WriteLine();

        // Using the TitleRank enum
        Console.WriteLine("=== Title Ranks ===");
        TitleRank playerRank = TitleRank.Beginner;
        Console.WriteLine($"Player's initial rank: {playerRank}");

        // Player levels up
        playerRank = TitleRank.Intermediate;
        Console.WriteLine($"Player leveled up! New rank: {playerRank}");

        // Check rank progression
        if (playerRank >= TitleRank.Intermediate)
        {
            Console.WriteLine("Player has unlocked advanced features!");
        }
        Console.WriteLine();

        // Using the PlayerMovement enum
        Console.WriteLine("=== Player Movement States ===");
        PlayerMovement movement = PlayerMovement.Idle;
        Console.WriteLine($"Player is currently: {movement}");

        // Player starts moving
        movement = PlayerMovement.Walk;
        Console.WriteLine($"Player started: {movement}");

        // Player speeds up
        movement = PlayerMovement.Run;
        Console.WriteLine($"Player is now: {movement}");

        // Player jumps
        movement = PlayerMovement.Jump;
        Console.WriteLine($"Player is: {movement}");
        Console.WriteLine();

        // Enum iteration example
        Console.WriteLine("=== All Weekdays ===");
        foreach (Weekday day in Enum.GetValues(typeof(Weekday)))
        {
            Console.WriteLine($"{day} - Day number: {(int)day + 1}");
        }
        Console.WriteLine();

        // Enum with switch statement example
        Console.WriteLine("=== Enemy State Actions ===");
        EnemyState enemyActionState = EnemyState.Chase;

        switch (enemyActionState)
        {
            case EnemyState.Idle:
                Console.WriteLine("Enemy is standing still.");
                break;
            case EnemyState.Patrol:
                Console.WriteLine("Enemy is patrolling the area.");
                break;
            case EnemyState.Attack:
                Console.WriteLine("Enemy is attacking!");
                break;
            case EnemyState.Chase:
                Console.WriteLine("Enemy is chasing the player!");
                break;
            case EnemyState.Flee:
                Console.WriteLine("Enemy is running away!");
                break;
            case EnemyState.Dead:
                Console.WriteLine("Enemy has been defeated.");
                break;
            default:
                Console.WriteLine("Unknown enemy state.");
                break;
        }
        Console.WriteLine();

        // Enum parsing example
        Console.WriteLine("=== Enum Parsing ===");
        string rankString = "Expert";
        if (Enum.TryParse<TitleRank>(rankString, out TitleRank parsedRank))
        {
            Console.WriteLine($"Successfully parsed '{rankString}' as: {parsedRank}");
        }
        else
        {
            Console.WriteLine($"Could not parse '{rankString}' as a TitleRank.");
        }

        // Getting all enum values as strings
        Console.WriteLine("\n=== All Player Movement States ===");
        string[] movementNames = Enum.GetNames(typeof(PlayerMovement));
        foreach (string name in movementNames)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine();

        // Using enums in methods
        Console.WriteLine("=== Enum in Method Parameters ===");
        DisplayFlightAction(FlightStatus.Gliding);
        DisplayFlightAction(FlightStatus.Diving);
    }

    // Method demonstrating enum as parameter
    static void DisplayFlightAction(FlightStatus status)
    {
        switch (status)
        {
            case FlightStatus.Ascending:
                Console.WriteLine("Character is gaining altitude.");
                break;
            case FlightStatus.Descending:
                Console.WriteLine("Character is losing altitude.");
                break;
            case FlightStatus.Stationary:
                Console.WriteLine("Character is hovering in place.");
                break;
            case FlightStatus.Gliding:
                Console.WriteLine("Character is gliding smoothly.");
                break;
            case FlightStatus.Diving:
                Console.WriteLine("Character is diving rapidly!");
                break;
        }
    }
}
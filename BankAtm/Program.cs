bool isAuthenticated = false;
var correctPin = "1234";
int attemptsLeft = 3;


while (!isAuthenticated && attemptsLeft > 0)
{
    Console.Write("Enter your PIN: ");
    string? enteredPin = Console.ReadLine();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        Console.WriteLine("Authentication successful!");
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Incorrect PIN. You have {attemptsLeft} attempt(s) left.");
    }
}


if (!isAuthenticated)
{
    Console.WriteLine("Authentication failed. Exiting program.");
    return;
}


// Atm Services
var balance  = 15000m;
bool isRunning = true;


while (isRunning)
{
    Console.WriteLine("1. Check Balance  2. Withdraw Cash  3. Deposit Cash  4. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Balance: {balance:N2} EGP");
            break;

        case "2":
            Console.WriteLine("Withdraw is coming soon.");
            break;

        case "3":
            Console.WriteLine("Deposit is coming soon.");
            break;

        case "4":
            isRunning = false;
            Console.WriteLine("Goodbye.");
            break;

        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            break;
    }


}
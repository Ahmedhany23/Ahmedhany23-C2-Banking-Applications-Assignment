bool isAuthenticated = false;
var correctPin =  "1234";
int attemptsLeft = 3;


while (!isAuthenticated && attemptsLeft > 0)
{
    Console.Write("Enter your PIN: ");
    string enteredPin = Console.ReadLine();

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


if(!isAuthenticated)
{
    Console.WriteLine("Authentication failed. Exiting program.");
    return;
}

Console.WriteLine("Welcome to the ATM!");
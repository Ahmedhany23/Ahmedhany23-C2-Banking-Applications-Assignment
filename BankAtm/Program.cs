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


var balance = 15000m;
var minWithdrawal = 100m;
var maxWithdrawal = 5000m;
var dailyLimit = 10000m;
int notes200 = 20;
int notes100 = 30;
decimal totalWithdrawn = 0m;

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
            Console.Write("Amount to withdraw: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Rejected: please enter a valid number.");
            }
            else if (amount < minWithdrawal)
            {
                Console.WriteLine($"Rejected: minimum withdrawal is {minWithdrawal:N0} EGP.");
            }
            else if (amount > maxWithdrawal)
            {
                Console.WriteLine($"Rejected: maximum per withdrawal is {maxWithdrawal:N0} EGP.");
            }
            else if (amount % 100 != 0)
            {
                Console.WriteLine("Rejected: amount must be a multiple of 100.");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Rejected: not enough balance.");
            }
            else if (amount > dailyLimit - totalWithdrawn)
            {
                Console.WriteLine($"Rejected: only {dailyLimit - totalWithdrawn:N0} EGP left in your daily limit.");
            }
            else
            {
             
                int used200 = Math.Min((int)(amount / 200), notes200); // Calculate how many 200 EGP notes can be used
                int used100 = (int)((amount - used200 * 200) / 100); // Calculate how many 100 EGP notes are needed for the remaining amount

                if (used100 > notes100)
                {
                    int cashInAtm = notes200 * 200 + notes100 * 100;
                    Console.WriteLine($"Rejected: the ATM cannot give this amount. Cash left: {cashInAtm:N0} EGP.");
                }
                else
                {
                    notes200 -= used200; // reduce the number of 200 EGP notes in the ATM
                    notes100 -= used100; // reduce the number of 100 EGP notes in the ATM
                    balance -= amount; // reduce the balance
                    totalWithdrawn += amount; // increase the total withdrawn amount for the day
                    Console.WriteLine($"Take: {used200} x 200, {used100} x 100");
                }
            }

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



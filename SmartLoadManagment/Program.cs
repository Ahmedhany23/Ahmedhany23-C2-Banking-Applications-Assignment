using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const string DateFormat = "dd/MM/yyyy";

/* Customer Information */
Console.Write("Application Date (DD/MM/YYYY): ");

DateTime applicationDate = DateTime.ParseExact(Console.ReadLine()!, DateFormat, CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string rawName = Console.ReadLine()!.Trim().ToLower();

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!.Trim();

Console.Write("Email: ");
string email = Console.ReadLine()!.Trim().ToLower();

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime birthDate = DateTime.ParseExact(Console.ReadLine()!, DateFormat, CultureInfo.InvariantCulture);

/* Employment Information */

Console.Write("Employment start date: ");
DateTime employmentDate = DateTime.ParseExact(Console.ReadLine()!, DateFormat, CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal income = decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly living expenses: ");
decimal expenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Existing monthly debt payments: ");
decimal debts = decimal.Parse(Console.ReadLine()!);

/* Financing request */

Console.Write("Requested amount: ");
decimal loanAmount = decimal.Parse(Console.ReadLine()!);

Console.Write("Duration in months: ");
int months = int.Parse(Console.ReadLine()!);

Console.Write("Annual interest rate (%): ");
decimal annualRate = decimal.Parse(Console.ReadLine()!);


// Validations
bool isValidId = nationalId.Length == 14;
for (int i = 0; i < nationalId.Length; i++)
{
    if (!char.IsAsciiDigit(nationalId[i]))
    {
        isValidId = false;
    }
}

string error = "";

if (!isValidId) error = "National identification number must contain exactly 14 digits.";
else if (birthDate > applicationDate) error = "Date of birth cannot be in the future.";
else if (employmentDate > applicationDate) error = "Employment start date cannot be in the future.";
else if (employmentDate < birthDate) error = "Employment start date cannot be earlier than the date of birth.";
else if (income <= 0) error = "Monthly net income must be greater than zero.";
else if (expenses < 0) error = "Monthly living expenses cannot be negative.";
else if (debts < 0) error = "Existing monthly debt payments cannot be negative.";
else if (loanAmount <= 0) error = "Requested financing amount must be greater than zero.";
else if (months <= 0) error = "Financing duration must be greater than zero.";
else if (annualRate < 0) error = "Annual interest rate cannot be negative.";

if (error != "")
{
    Console.WriteLine($"Error: {error}");
    return;
}


// Clean the name: capital first letter, single spaces
string fullName = "";
bool startOfWord = true;

for (int i = 0; i < rawName.Length; i++)
{
    char letter = rawName[i];
    if (letter == ' ')
    {
        if (!startOfWord) fullName += " ";
        startOfWord = true;
    }
    else
    {
        fullName += startOfWord ? char.ToUpper(letter) : char.ToLower(letter);
        startOfWord = false;
    }
}


string emailProvider = email.Split('@')[1];
string lastFour = nationalId.Substring(nationalId.Length - 4);
string maskedId = "**********" + lastFour;
string reference = $"LN-{applicationDate:yyyyMMdd}-{lastFour}";

int age = applicationDate.Year - birthDate.Year;
if (birthDate.AddYears(age) > applicationDate) age--;

int employmentMonths = (applicationDate.Year - employmentDate.Year) * 12 + applicationDate.Month - employmentDate.Month;
if (applicationDate.Day < employmentDate.Day) employmentMonths--;


Console.WriteLine($"\n{reference}\n{fullName}\n{maskedId}\n{email} ({emailProvider})");
Console.WriteLine($"Age: {age} years, Employment: {employmentMonths} months");
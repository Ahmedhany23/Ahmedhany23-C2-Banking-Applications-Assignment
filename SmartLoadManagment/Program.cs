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

// Story 2.3 - Financing Plans and Comparison
decimal monthlyRate = annualRate / 100 / 12;

// Flat interest

decimal flatInterest = Math.Round(loanAmount * annualRate / 100 * months / 12, 2, MidpointRounding.AwayFromZero);
decimal flatTotal = loanAmount + flatInterest;
decimal flatInstallment = Math.Round(flatTotal / months, 2, MidpointRounding.AwayFromZero);

// Reducing balance (0% needs its own formula)
decimal installment;
if (annualRate == 0)
{
    installment = loanAmount / months;
}
else
{
    decimal discount = (decimal)Math.Pow((double)(1 + monthlyRate), -months);
    installment = loanAmount * monthlyRate / (1 - discount);
}
installment = Math.Round(installment, 2, MidpointRounding.AwayFromZero);

// Total interest comes from the repayment schedule
decimal remaining = loanAmount;
decimal reducingInterest = 0m;
for (int i = 1; i <= months; i++)
{
    decimal interest = Math.Round(remaining * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal principal = i == months ? remaining : installment - interest; // last payment closes the loan
    reducingInterest += interest;
    remaining -= principal;
}
decimal reducingTotal = loanAmount + reducingInterest;

string lowerCost = "Both cost the same";
if (reducingTotal < flatTotal) lowerCost = "Reducing Balance";
else if (flatTotal < reducingTotal) lowerCost = "Flat Interest";

Console.WriteLine($"\n{"EGP",-22}{"Flat",15}{"Reducing",15}{"Difference",15}");
Console.WriteLine($"{"Monthly Installment",-22}{flatInstallment,15:N2}{installment,15:N2}{Math.Abs(flatInstallment - installment),15:N2}");
Console.WriteLine($"{"Total Interest",-22}{flatInterest,15:N2}{reducingInterest,15:N2}{Math.Abs(flatInterest - reducingInterest),15:N2}");
Console.WriteLine($"{"Total Repayment",-22}{flatTotal,15:N2}{reducingTotal,15:N2}{Math.Abs(flatTotal - reducingTotal),15:N2}");
Console.WriteLine($"Lower Total Cost : {lowerCost}");

// Story 2.2 - Financial Assessment

decimal disposableIncome = income - expenses - debts;
decimal currentRatio = debts / income * 100;
decimal totalDebt = debts + installment;
decimal updatedRatio = totalDebt / income * 100;
decimal remainingIncome = income - expenses - totalDebt;

Console.WriteLine($"\nDisposable Income Before Financing : {disposableIncome:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio       : {currentRatio:F2}%");
Console.WriteLine($"Total Monthly Debt After Financing : {totalDebt:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio       : {updatedRatio:F2}%");
Console.WriteLine($"Remaining Monthly Income           : {remainingIncome:N2} EGP");


// Story 2.4 - Eligibility and Risk
string reasons = "";
if (age < 21 || age > 60)
    reasons += "- Customer age must be between 21 and 60 years.\n";
if (income < 5000)
    reasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
if (employmentMonths < 6)
    reasons += "- Employment duration must be at least 6 completed months.\n";
if (months < 6 || months > 60)
    reasons += "- Financing duration must be between 6 and 60 months.\n";
if (loanAmount > 500000)
    reasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
if (updatedRatio > 40)
    reasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
if (remainingIncome < 2000)
    reasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";


bool isApproved = reasons == "";

string risk;
if (updatedRatio <= 20) risk = "Low Risk";
else if (updatedRatio <= 30) risk = "Medium Risk";
else if (updatedRatio <= 40) risk = "High Risk";
else risk = "Unacceptable Risk";

Console.WriteLine($"\nRisk Classification  : {risk}");
Console.WriteLine($"Application Decision : {(isApproved ? "APPROVED" : "REJECTED")}");

if (!isApproved)
{
    Console.WriteLine($"Rejection Reasons:\n{reasons}");
}

// Story 2.5 - Repayment Schedule (approved applications only)

if (isApproved)
{
    Console.WriteLine($"\nFirst Payment Date : {applicationDate.AddMonths(1):dd/MM/yyyy}");
    Console.WriteLine($"Final Payment Date : {applicationDate.AddMonths(months):dd/MM/yyyy}");

    Console.WriteLine("\nMONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine($"{"No.",-5}{"Due Date",-12}{"Opening",14}{"Payment",12}{"Interest",12}{"Principal",12}{"Closing",14}");

    decimal openingBalance = loanAmount;

    for (int i = 1; i <= months; i++)
    {
        DateTime dueDate = applicationDate.AddMonths(i);
        decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);

        // The final payment clears whatever is left
        decimal payment = i == months ? openingBalance + interest : installment;
        decimal principal = payment - interest;
        decimal closingBalance = openingBalance - principal;

        Console.WriteLine($"{i,-5}{dueDate,-12:dd/MM/yyyy}{openingBalance,14:N2}{payment,12:N2}{interest,12:N2}{principal,12:N2}{closingBalance,14:N2}");

        openingBalance = closingBalance;
    }
}

// Story 2.6 - Final Financing Report

string doubleLine = new string('=', 94);
string line = new string('-', 94);

Console.WriteLine($"\n{doubleLine}");
Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(doubleLine);
Console.WriteLine($"Customer Reference : {reference}");
Console.WriteLine($"Application Date : {applicationDate:dd/MM/yyyy}");

Console.WriteLine($"{line}\nCUSTOMER PROFILE");
Console.WriteLine($"Full Name : {fullName}");
Console.WriteLine($"National ID : {maskedId}");
Console.WriteLine($"Email : {email}");
Console.WriteLine($"Email Provider : {emailProvider}");
Console.WriteLine($"Date of Birth : {birthDate:dd/MM/yyyy}");
Console.WriteLine($"Age : {age} years");
Console.WriteLine($"Employment Start Date : {employmentDate:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration : {employmentMonths} months");

Console.WriteLine($"{line}\nREQUESTED FINANCING");
Console.WriteLine($"Financing Amount : {loanAmount:N2} EGP");
Console.WriteLine($"Financing Duration : {months} months");
Console.WriteLine($"Annual Interest Rate : {annualRate:F2}%");

Console.WriteLine($"{line}\nFINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income : {income:N2} EGP");
Console.WriteLine($"Monthly Living Expenses : {expenses:N2} EGP");
Console.WriteLine($"Existing Monthly Debt Payments : {debts:N2} EGP");
Console.WriteLine($"Disposable Income Before Financing : {disposableIncome:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio : {currentRatio:F2}%");
Console.WriteLine($"Total Monthly Debt After Financing : {totalDebt:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio : {updatedRatio:F2}%");
Console.WriteLine($"Remaining Monthly Income : {remainingIncome:N2} EGP");

Console.WriteLine($"{line}\nFINANCING PLANS COMPARISON");
Console.WriteLine($"{"EGP",-22}{"Flat Interest",18}{"Reducing Balance",20}{"Difference",16}");
Console.WriteLine($"{"Monthly Installment",-22}{flatInstallment,18:N2}{installment,20:N2}{Math.Abs(flatInstallment - installment),16:N2}");
Console.WriteLine($"{"Total Interest",-22}{flatInterest,18:N2}{reducingInterest,20:N2}{Math.Abs(flatInterest - reducingInterest),16:N2}");
Console.WriteLine($"{"Total Repayment",-22}{flatTotal,18:N2}{reducingTotal,20:N2}{Math.Abs(flatTotal - reducingTotal),16:N2}");
Console.WriteLine($"Lower Total Cost : {lowerCost}");

Console.WriteLine($"{line}\nRISK AND ELIGIBILITY");
Console.WriteLine($"Risk Classification : {risk}");
Console.WriteLine($"Application Decision : {(isApproved ? "APPROVED" : "REJECTED")}");

if (!isApproved)
{
    Console.Write($"Rejection Reasons:\n{reasons}");
}
else
{
    Console.WriteLine($"First Payment Date : {applicationDate.AddMonths(1):dd/MM/yyyy}");
    Console.WriteLine($"Final Payment Date : {applicationDate.AddMonths(months):dd/MM/yyyy}");

    Console.WriteLine($"{line}\nMONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine($"{"No.",-5}{"Due Date",-12}{"Opening",14}{"Payment",12}{"Interest",12}{"Principal",12}{"Closing",14}");

    decimal openingBalance = loanAmount;

    for (int i = 1; i <= months; i++)
    {
        DateTime dueDate = applicationDate.AddMonths(i);
        decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment = i == months ? openingBalance + interest : installment;
        decimal principal = payment - interest;
        decimal closingBalance = openingBalance - principal;

        Console.WriteLine($"{i,-5}{dueDate,-12:dd/MM/yyyy}{openingBalance,14:N2}{payment,12:N2}{interest,12:N2}{principal,12:N2}{closingBalance,14:N2}");
        openingBalance = closingBalance;
    }
}

Console.WriteLine(doubleLine);
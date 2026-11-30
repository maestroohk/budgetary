// Budgetary: a personal finance app.

const string Currency = "USD";
const decimal LowBalanceWarning = 100m;

Console.WriteLine("Welcome to Budgetary!");
Console.WriteLine("=====================");
Console.WriteLine();


Console.WriteLine("What's your name?");
string? name  = Console.ReadLine();

Console.WriteLine($"Hello {name}! Let's take control of your money.");

string appName = "Budgetary";
DateTime today = DateTime.Now;
decimal startingBalance = 1250.5m;


Console.WriteLine();
Console.WriteLine($"{appName} | {today:dddd, dd, MMMM yyyy}");
Console.WriteLine($"Starting Balance: {startingBalance} {Currency}");


// One transaction
DateOnly date = DateOnly.FromDateTime(today);
string description = "Groceries";
decimal amount = 120.75m;
int transactionCount = 0;

decimal balance = startingBalance;
balance -= amount;
transactionCount++;

bool isLow = balance < LowBalanceWarning;

Console.WriteLine();
Console.WriteLine($"{date:yyyy-MM-dd} {description, -12} {-amount,10:N2}");
Console.WriteLine($"Balance after {transactionCount} transaction(s): {balance:N2} {Currency}");
Console.WriteLine($"Low balance? {isLow}");


// Budget maths
var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
var dailyBudget = balance / daysInMonth;
Console.WriteLine($"You can spend {dailyBudget:N2} {Currency} per day for {daysInMonth} days.");
// Budgetary: a personal finance app.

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
Console.WriteLine($"Starting Balance: {startingBalance}");
Console.WriteLine($"Rent: {950m, 10:N2}");
Console.WriteLine($"Groceries: {120.75m, 10:N2}");
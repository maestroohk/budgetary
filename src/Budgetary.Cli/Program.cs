
// Budgetary: a personal finance app.

const string Currency = "USD";
const decimal LowBalanceWarning = 100m;

decimal balance = 0m;
decimal totalIncome = 0m;
decimal totalExpense = 0m;
int transactionCount = 0;
bool running = true;


PrintHeader();


while (running)
{
    PrintMenu();
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            
            if (TryReadAmount("Income amount: ", out decimal income))
            {
                balance += income;
                totalIncome += income;
                transactionCount++;
                Console.WriteLine($"Added {FormatMoney(income)}.");
            }
            break;
        
        case "2":
            if (TryReadAmount("Expense amount: ", out decimal expense))
            {
                if (CanAfford(balance, expense))
                {
                    balance -= expense;
                    totalExpense += expense;
                    transactionCount++;
                    Console.WriteLine($"Spent {FormatMoney(expense)}.");
                }
                else
                {
                    Console.WriteLine($"Declined: insufficient funds. Balance is {FormatMoney(balance)}");
                }
            }
            break;
        
        case "3":
            PrintSummary(totalIncome, totalExpense, balance, transactionCount);
            break;
        
        case "4":
            if (TryReadAmount("Monthly saving: ", out decimal monthlySaving))
            {
                PrintProjection(balance, monthlySaving);
            }
            break;
        
        case "5":
            running = false;
            break;
        
        default:
            Console.WriteLine($"'{choice}' is not an option. Pick 1-5.");
            break;
    }
}

Console.WriteLine("Goodbye!");

static void PrintHeader()
{
    Console.WriteLine("Welcome to Budgetary!");
    Console.WriteLine("=====================");
}

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("1) Add income");
    Console.WriteLine("2) Add expense");
    Console.WriteLine("3) Show summary");
    Console.WriteLine("4) Savings projection");
    Console.WriteLine("5) Quit");
    Console.Write("Choose an option: ");
}

static string FormatMoney(decimal amount) => $"{amount:N2} {Currency}";
static bool CanAfford(decimal balance, decimal amount) => amount <= balance;

static bool TryReadAmount(string prompt, out decimal amount)
{
    Console.Write(prompt);
    if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
    {
        return true;
    }

    Console.WriteLine("Enter a positive number, e.g. 250.00");
    return false;
}

static string GetStatus(decimal balance) => balance switch
{
    0m => "Empty",
    < LowBalanceWarning => "Low",
    _ => "Healthy"
};

static void PrintSummary(decimal income, decimal expenses, decimal balance, int transactionCount)
{
    Console.WriteLine($"Income:       {FormatMoney(income),16}");
    Console.WriteLine($"Expenses:     {FormatMoney(expenses),16}");
    Console.WriteLine($"Balance:      {FormatMoney(balance),16}");
    Console.WriteLine($"Transactions: {transactionCount,16}");
    Console.WriteLine($"Status:       {GetStatus(balance),16}");
}

static void PrintProjection(decimal startingBalance, decimal monthlySaving, int months = 12)
{
    decimal projected = startingBalance;
    for (int month = 1; month <= months; month++)
    {
        projected += monthlySaving;
        Console.WriteLine($"Month {month, 2}: {FormatMoney(projected), 16}");
    }
}

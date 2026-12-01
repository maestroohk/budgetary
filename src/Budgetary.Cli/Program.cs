
// Budgetary: a personal finance app.

const string Currency = "USD";
const decimal LowBalanceWarning = 100m;

decimal balance = 0m;
decimal totalIncome = 0m;
decimal totalExpense = 0m;
int transactionCount = 0;
bool running = true;


Console.WriteLine("Welcome to Budgetary!");
Console.WriteLine("=====================");


while (running)
{
    Console.WriteLine();
    Console.WriteLine("1) Add income");
    Console.WriteLine("2) Add expense");
    Console.WriteLine("3) Show summary");
    Console.WriteLine("4) Savings projection");
    Console.WriteLine("5) Quit");
    Console.Write("Choose an option: ");
    
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Amount: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal income) && income > 0)
            {
                balance += income;
                totalIncome += income;
                transactionCount++;
                Console.WriteLine($"Added {income:N2} {Currency}.");
            }
            else
            {
                Console.WriteLine("Enter a positive number, e.g. 250.00");
            }
            break;
        
        case "2":
            Console.WriteLine("Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal expense) || expense <= 0)
            {
                Console.WriteLine("Enter a positive number, e.g. 45.50");
            }
            else if (expense > balance)
            {
                Console.WriteLine($"Declined: insufficient funds. Balance is {balance:N2} {Currency}");
            }
            else
            {
                balance -= expense;
                totalIncome += expense;
                transactionCount++;
                Console.WriteLine($"Spent {expense:N2} {Currency}.");
            }
            break;
        
        case "3":
            string status = balance switch
            {
                0m => "Empty",
                < LowBalanceWarning => "Low",
                _ => "Healthy"

            };
            Console.WriteLine($"Income: {totalIncome, 12:N2} {Currency}");
            Console.WriteLine($"Expenses: {totalExpense, 12:N2} {Currency}");
            Console.WriteLine($"Balance: {balance, 12:N2} {Currency}");
            Console.WriteLine($"Transactions: {transactionCount, 12} {Currency}");
            Console.WriteLine($"Status: {status, 12} {Currency}");
            break;
        
        case "4":
            Console.WriteLine("Monthly saving: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal monthlySaving) && monthlySaving > 0)
            {
                decimal projected = balance;
                for (int month = 1; month <= 12; month++)
                {
                    projected += monthlySaving;
                    Console.WriteLine($"Month {month,2}: {projected,12:N2} {Currency}");
                }
            }
            else
            {
                Console.WriteLine("Enter a positive number, e.g. 100.00");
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
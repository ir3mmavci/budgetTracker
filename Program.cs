using System.Globalization;

var transactions = new List<Transaction>();
var culture = CultureInfo.CurrentCulture;

while (true)
{
    Console.WriteLine("\n--- Personal Budget Tracker ---");
    Console.WriteLine("1. Add Income");
    Console.WriteLine("2. Add Expense");
    Console.WriteLine("3. View All Transactions");
    Console.WriteLine("4. Balance Summary");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddTransaction(transactions, true, culture);
            break;
        case "2":
            AddTransaction(transactions, false, culture);
            break;
        case "3":
            ListTransactions(transactions);
            break;
        case "4":
            ShowSummary(transactions);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

static void AddTransaction(List<Transaction> list, bool isIncome, CultureInfo culture)
{
    Console.Write("Amount: ");
    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, culture, out decimal amount) || amount <= 0)
    {
        Console.WriteLine("Invalid amount.");
        return;
    }

    Console.Write("Category (Food, Transport, Bills, etc.): ");
    string category = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrEmpty(category)) category = "General";

    Console.Write("Note: ");
    string note = Console.ReadLine()?.Trim() ?? "";

    list.Add(new Transaction(isIncome, amount, category, note, DateTime.Now));
    Console.WriteLine("Transaction saved.");
}

static void ListTransactions(List<Transaction> list)
{
    if (list.Count == 0)
    {
        Console.WriteLine("No transactions found.");
        return;
    }

    Console.WriteLine("\n--- Transaction History ---");
    foreach (var item in list)
    {
        string type = item.IsIncome ? "[INCOME]" : "[EXPENSE]";
        string sign = item.IsIncome ? "+" : "-";
        Console.WriteLine($"{item.Date:yyyy-MM-dd HH:mm} {type} {sign}{item.Amount:N2} | {item.Category} - {item.Note}");
    }
}

static void ShowSummary(List<Transaction> list)
{
    decimal totalIncome = list.Where(x => x.IsIncome).Sum(x => x.Amount);
    decimal totalExpense = list.Where(x => !x.IsIncome).Sum(x => x.Amount);
    decimal balance = totalIncome - totalExpense;

    Console.WriteLine("\n--- Summary ---");
    Console.WriteLine($"Total Income  : {totalIncome:N2}");
    Console.WriteLine($"Total Expense : {totalExpense:N2}");
    Console.WriteLine($"Net Balance   : {balance:N2}");
}

record Transaction(bool IsIncome, decimal Amount, string Category, string Note, DateTime Date);


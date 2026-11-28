namespace WalterBudget3.Models;
public sealed class Budget {
 public string Name { get; set; } = "";
 public List<BudgetItem> Items { get; set; } = [];
 public Budget Clone() => new() { Name = Name, Items = Items.Select(x=>x.Clone()).ToList() };
 public decimal TotalCosts => Items.Where(x=>x.Amount<0).Sum(x=>-x.Amount);
 public decimal TotalPaid => Items.Where(x=>x.Amount<0 && x.Paid).Sum(x=>-x.Amount);
 public decimal TotalSum => Items.Sum(x=>x.Amount);
}
public sealed class BudgetItem {
 public string Name { get; set; } = "";
 public decimal Amount { get; set; }
 public bool Paid { get; set; }
 public BudgetItem Clone() => new() {Name=Name,Amount=Amount,Paid=Paid};
}
public sealed class BudgetLedger {
 public string Month { get; set; } = "";
 public List<Budget> Budgets { get; set; } = [];
 public Dictionary<string,List<Budget>> History { get; set; } = [];
}
public sealed class BudgetSnapshot {
 public string Month { get; init; } = "";
 public List<Budget> Budgets { get; init; } = [];
 public Dictionary<string,List<Budget>> History { get; init; } = [];
}
public sealed class MonthChangedException : Exception { }
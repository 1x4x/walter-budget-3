using System.Text.Json;
using WalterBudget3.Models;
namespace WalterBudget3.Services;
public sealed class BudgetStore {
 private readonly SemaphoreSlim gate=new(1,1);
 private readonly string ledgerPath,oldPath;
 private readonly JsonSerializerOptions json=new(JsonSerializerDefaults.Web){WriteIndented=true};
 public BudgetStore(IWebHostEnvironment env) {
  var dir=Path.Combine(env.ContentRootPath,"Data"); Directory.CreateDirectory(dir);
  ledgerPath=Path.Combine(dir,"payment-ledger.json");oldPath=Path.Combine(dir,"budgets.json");
 }
 private static string CurrentMonth()=>DateTime.Now.ToString("yyyy-MM");
 public async Task<BudgetSnapshot> LoadAsync(CancellationToken ct=default) {
  await gate.WaitAsync(ct);try{return Snapshot(await ReadAsync(ct));}finally{gate.Release();}
 }
 public async Task SaveAsync(string month,IEnumerable<Budget> budgets,CancellationToken ct=default) {
  var copy=budgets.Select(x=>x.Clone()).ToList();
  if(copy.Count>100||copy.Any(b=>b.Name is null||b.Name.Length>100||b.Items is null||b.Items.Count>20||
   b.Items.Any(i=>i.Name is null||i.Name.Length>200||i.Amount is < -1000000000000m or > 1000000000000m)))
   throw new ArgumentException("Invalid budget or item.");
  foreach(var item in copy.SelectMany(b=>b.Items).Where(i=>i.Amount>=0))item.Paid=false;
  await gate.WaitAsync(ct);
  try{var ledger=await ReadAsync(ct);if(ledger.Month!=month)throw new MonthChangedException();
   ledger.Budgets=copy;await WriteAsync(ledger,ct);}finally{gate.Release();}
 }
 private async Task<BudgetLedger> ReadAsync(CancellationToken ct) {
  BudgetLedger ledger;
  if(File.Exists(ledgerPath)){
   await using var stream=File.OpenRead(ledgerPath);
   ledger=await JsonSerializer.DeserializeAsync<BudgetLedger>(stream,json,ct)??throw new InvalidDataException("Invalid ledger");
  }else{
   List<Budget>? old=null;
   if(File.Exists(oldPath)){
    await using var stream=File.OpenRead(oldPath);
    old=await JsonSerializer.DeserializeAsync<List<Budget>>(stream,json,ct);
   }
   ledger=new BudgetLedger{Month=CurrentMonth(),Budgets=old??Initial()};
   await WriteAsync(ledger,ct);
  }
  ledger.History??=[]; ledger.Budgets??=[];
  if(string.CompareOrdinal(ledger.Month,CurrentMonth())<0){
   ledger.History[ledger.Month]=ledger.Budgets.Select(x=>x.Clone()).ToList();
   ledger.Budgets=ledger.Budgets.Select(x=>x.Clone()).ToList();
   foreach(var item in ledger.Budgets.SelectMany(x=>x.Items))item.Paid=false;
   ledger.Month=CurrentMonth();await WriteAsync(ledger,ct);
  }
  return ledger;
 }
 private async Task WriteAsync(BudgetLedger ledger,CancellationToken ct){
  var temp=ledgerPath+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   await using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.Asynchronous))
    await JsonSerializer.SerializeAsync(stream,ledger,json,ct);
   File.Move(temp,ledgerPath,true);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 private static BudgetSnapshot Snapshot(BudgetLedger source)=>new(){
  Month=source.Month,Budgets=source.Budgets.Select(x=>x.Clone()).ToList(),
  History=source.History.ToDictionary(x=>x.Key,x=>x.Value.Select(b=>b.Clone()).ToList())
 };
 private static List<Budget> Initial()=>Enumerable.Range(1,4).Select(n=>new Budget{
  Name=$"Budget {n}",Items=Enumerable.Range(0,9).Select(i=>n==1?i switch{
   0=>new BudgetItem{Name="Salary",Amount=50000},
   1=>new BudgetItem{Name="Rent",Amount=-12000},
   2=>new BudgetItem{Name="Electricity",Amount=-1000},
   _=>new BudgetItem()
  }:new BudgetItem()).ToList()
 }).ToList();
}
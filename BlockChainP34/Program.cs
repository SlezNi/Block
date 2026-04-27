using BlockChainP34.Models;
using BlockChainP34.Service;

var displayService = new DisplayService();
var blockchainService = new BlockChainService();

blockchainService.AddBlock(new List<Transaction>
{
    TransactionService.CreateTransaction("Alice", "Bob", 10)
});

blockchainService.AddBlock(new List<Transaction>
{
    TransactionService.CreateTransaction("Alice", "Bob", 20),
    TransactionService.CreateTransaction("Bob", "Alice", 5)
});

displayService.DisplayBlockchain(blockchainService.Chain);
var explorer = new BlockchainExplorer(blockchainService);

Console.WriteLine("\n=== ANALYTICS ===");
Console.WriteLine("Total volume: " + explorer.GetTotalVolume());

var largest = explorer.GetLargestTransaction();
if (largest != null)
{
    Console.WriteLine("Largest transaction: " + largest.Amount);
}

var history = explorer.GetAddressHistory("Alice");

Console.WriteLine("Alice history:");
foreach (var tx in history)
{
    Console.WriteLine(tx.ToString());
}
Console.ReadLine();

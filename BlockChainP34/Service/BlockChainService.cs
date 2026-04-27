using BlockChainP34.Models;

namespace BlockChainP34.Service;

public class BlockChainService
{
    public List<Block> Chain { get; set; } = new();
    private HashingService _hashing = new();

    public BlockChainService()
    {
        CreateGenesis();
    }

    private void CreateGenesis()
    {
        var block = new Block(0, new List<Transaction>(), "0", DateTime.UtcNow);
        block.Hash = _hashing.ComputeHash(block);
        Chain.Add(block);
    }

    public void AddBlock(List<Transaction> transactions)
    {
        var last = Chain.Last();
        var block = new Block(Chain.Count, transactions, last.Hash, DateTime.UtcNow);
        block.Hash = _hashing.ComputeHash(block);
        Chain.Add(block);
    }
}

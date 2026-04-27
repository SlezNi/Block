using BlockChainP34.Models;

namespace BlockChainP34.Service;

public class DisplayService
{
    public void DisplayBlockchain(List<Block> chain)
    {
        foreach (var block in chain)
        {
            Console.WriteLine($"Block {block.Index}");
            Console.WriteLine($"Hash: {block.Hash}");
            Console.WriteLine($"Prev: {block.PrevHash}");
            foreach (var tx in block.Transactions)
            {
                Console.WriteLine(tx.ToString());
            }
            Console.WriteLine("----------------------");
        }
    }
}

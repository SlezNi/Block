using System.Collections.Generic;

namespace BlockChainP34.Models;

public class Block
{
    public int Index { get; set; }
    public DateTime Timestamp { get; set; }
    public List<Transaction> Transactions { get; set; }
    public string Hash { get; set; }
    public string PrevHash { get; set; }
    public int Nonce { get; set; }

    public Block(int index, List<Transaction> transactions, string prevHash, DateTime timestamp)
    {
        Index = index;
        Transactions = transactions;
        PrevHash = prevHash;
        Timestamp = timestamp;
        Hash = "";
        Nonce = 0;
    }
}

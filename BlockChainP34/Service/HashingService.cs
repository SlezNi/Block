using System.Security.Cryptography;
using System.Text;
using BlockChainP34.Models;

namespace BlockChainP34.Service;

public class HashingService
{
    public string ComputeHash(Block block)
    {
        var data = string.Concat(block.Transactions.Select(t => t.ToRawString()));
        string raw = $"{block.Index}{block.Timestamp}{data}{block.PrevHash}{block.Nonce}";
        return Compute(raw);
    }

    private string Compute(string raw)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLower();
    }
}

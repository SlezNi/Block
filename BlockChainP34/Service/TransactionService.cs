using BlockChainP34.Models;

namespace BlockChainP34.Service;

public static class TransactionService
{
    public static Transaction CreateTransaction(string from, string to, decimal amount)
    {
        return new Transaction(from, to, amount);
    }
}

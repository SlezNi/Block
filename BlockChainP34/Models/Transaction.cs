namespace BlockChainP34.Models;

public class Transaction
{
    public string Id { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public decimal Amount { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public Transaction(string from, string to, decimal amount)
    {
        From = from;
        To = to;
        Amount = amount;
        Id = Guid.NewGuid().ToString();
    }

    public string ToRawString()
    {
        return $"{From}{To}{Amount}{TimeStamp:o}";
    }

    public override string ToString()
    {
        return $"Transaction: {Id}, From: {From}, To: {To}, Amount: {Amount}, Time: {TimeStamp}";
    }
}

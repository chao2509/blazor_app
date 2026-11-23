namespace blazor_app.Models;

public class TransactionDTO
{
    public int Id { get; set; }
    public string Type { get; set; } = ""; // "Deposit" hoặc "Withdraw"
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

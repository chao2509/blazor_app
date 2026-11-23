using blazor_app.Models;

namespace blazor_app.Services;

public class WalletStateService
{
    //State số dư ví
    public decimal Balance { get; set; } = 2499.73m;

    //State lịch sử giao dịch
    public List<TransactionDTO> Transactions { get; set; } = new List<TransactionDTO>()
    {
        new TransactionDTO { Id = 1, Type = "Deposit", Amount = 500, CreatedAt = new DateTime(2026, 1, 19, 15, 0, 0) },
        new TransactionDTO { Id = 2, Type = "Withdraw", Amount = 200, CreatedAt = new DateTime(2026, 1, 20, 10, 0, 0) },
        new TransactionDTO { Id = 3, Type = "Withdraw", Amount = 200, CreatedAt = new DateTime(2026, 1, 20, 10, 0, 0) },
        new TransactionDTO { Id = 4, Type = "Deposit", Amount = 500, CreatedAt = new DateTime(2026, 1, 19, 15, 0, 0) }
    };

    //State của modal: loại giao dịch đang mở (Deposit / Withdraw) và số tiền người dùng nhập
    public string ModalType { get; set; } = "Deposit";
    public decimal? Amount { get; set; }

    public string ModalTitle => ModalType == "Deposit" ? "Deposit Money" : "Withdraw Money";


    public void OpenModal(string type)
    {
        ModalType = type;
        Amount = null;
        SetState();
    }

    //Kiểm tra số tiền hợp lệ, trả về thông báo lỗi (rỗng nếu hợp lệ)
    public string GetError()
    {
        if (Amount == null)
        {
            return "";
        }
        if (Amount <= 0)
        {
            return "Số tiền phải là một số dương hợp lệ";
        }
        if (ModalType == "Withdraw" && Amount > Balance)
        {
            return "Số tiền rút không được lớn hơn số dư hiện tại";
        }
        return "";
    }

    public bool IsValid => Amount != null && GetError() == "";


    public void Submit()
    {
        if (!IsValid)
        {
            return;
        }

        decimal amount = Amount!.Value;
        if (ModalType == "Deposit")
        {
            Balance += amount;
        }
        else
        {
            Balance -= amount;
        }

        //Thêm giao dịch mới lên đầu lịch sử
        Transactions.Insert(0, new TransactionDTO
        {
            Id = Transactions.Count + 1,
            Type = ModalType,
            Amount = amount,
            CreatedAt = DateTime.Now
        });

        Amount = null;
        SetState();
    }



    public event Action? OnChange;

    public void SetState() => OnChange?.Invoke();
}

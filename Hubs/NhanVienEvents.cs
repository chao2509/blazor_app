namespace blazor_app.Hubs;

// Tên sự kiện dùng chung cho Hub (SendAsync) và component (On<T>)
public static class NhanVienEvents
{
    public const string ReceiveAll = "ReceiveAllNhanVien";
    public const string Receive = "ReceiveNhanVien";
    public const string ReceiveEditing = "ReceiveEditingNhanVien";
    public const string NotFound = "NhanVienNotFound";
    public const string Deleted = "NhanVienDeleted";
    public const string OnlineCount = "OnlineCount";
}

using System.Net;
using blazor_app.Models;
using Microsoft.AspNetCore.SignalR;

namespace blazor_app.Hubs;

public class NhanVienHub : Hub
{
    private const string Api = "QuanLyNhanVienApi";

    private static int _online;

    private readonly HttpClient _http;

    public NhanVienHub(IHttpClientFactory factory) => _http = factory.CreateClient("api-nhanvien");

    public override async Task OnConnectedAsync()
    {
        int count = Interlocked.Increment(ref _online);
        await Clients.All.SendAsync(NhanVienEvents.OnlineCount, count);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        int count = Interlocked.Decrement(ref _online);
        await Clients.All.SendAsync(NhanVienEvents.OnlineCount, count);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task GetAllNhanVien()
    {
        var ds = await _http.GetFromJsonAsync<NhanVienWSDTO[]>($"{Api}/LayDanhSachNhanVien");
        await Clients.All.SendAsync(NhanVienEvents.ReceiveAll, ds);
    }

    public async Task GetNhanVienById(int ma)
    {
        using var response = await _http.GetAsync($"{Api}/LayThongTinNhanVien?maNhanVien={ma}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            await Clients.All.SendAsync(NhanVienEvents.NotFound, ma);
            return;
        }

        EnsureSuccess(response);
        var nv = await response.Content.ReadFromJsonAsync<NhanVienWSDTO>();
        await Clients.All.SendAsync(NhanVienEvents.Receive, nv);
    }

    // Trả về thông báo lỗi cho nơi gọi, null nếu thêm thành công
    public async Task<string?> InsertNhanVien(NhanVienWSDTO nv)
    {
        using (var existing = await _http.GetAsync($"{Api}/LayThongTinNhanVien?maNhanVien={nv.MaNhanVien}"))
        {
            if (existing.IsSuccessStatusCode)
            {
                return $"Mã nhân viên {nv.MaNhanVien} đã tồn tại.";
            }

            if (existing.StatusCode != HttpStatusCode.NotFound)
            {
                EnsureSuccess(existing);
            }
        }

        using var response = await _http.PostAsJsonAsync($"{Api}/ThemNhanVien", nv);
        EnsureSuccess(response);

        await GetAllNhanVien();
        return null;
    }

    public async Task UpdateNhanVien(NhanVienWSDTO nv)
    {
        // PUT trả về 204, không có body để đọc
        using var response = await _http.PutAsJsonAsync(
            $"{Api}/CapNhatThongTinNhanVien?maNhanVien={nv.MaNhanVien}", nv);
        EnsureSuccess(response);

        await GetNhanVienById(nv.MaNhanVien);
        await GetAllNhanVien();
    }

    public async Task DeleteNhanVien(int ma)
    {
        // API xóa đặt tên tham số là maSinhVien
        using var response = await _http.DeleteAsync($"{Api}/XoaNhanVien?maSinhVien={ma}");
        EnsureSuccess(response);

        await Clients.All.SendAsync(NhanVienEvents.Deleted, ma);
        await GetAllNhanVien();
    }

    public async Task EditingNhanVien(NhanVienWSDTO nv)
    {
        // Gửi kèm ConnectionId để tab gửi biết mà bỏ qua
        await Clients.All.SendAsync(NhanVienEvents.ReceiveEditing, Context.ConnectionId, nv);
    }

    // HubException là loại lỗi có nội dung được gửi về client
    private static void EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new HubException($"API trả về lỗi {(int)response.StatusCode}.");
        }
    }
}

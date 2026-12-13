using System.Diagnostics.Metrics;
using blazor_app.Hubs;
using blazor_app.Services;
var builder = WebApplication.CreateBuilder(args);

//Thêm thư viện server cho blazor server
//DI Các thư viện
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
//Thư viện gọi api
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("api-nhanvien", client =>
{
    client.BaseAddress = new Uri("https://svcy.myclass.vn/api/");
});
builder.Services.AddSignalR();



//DI service quản lý state
builder.Services.AddScoped<WalletStateService>();



var app = builder.Build();

//Middleware để chạy web .net blazor server side
app.UseRouting();
app.UseStaticFiles(); //Sử dụng thư mục wwwroot để chứa nội dung hình ảnh css cho website
app.MapBlazorHub(); // hub client để cập nhật giao diện
app.MapHub<NhanVienHub>("/nhanvien-hub");
app.MapFallbackToPage("/_Host");//Chọn ra trang mặc định của web



app.Run();

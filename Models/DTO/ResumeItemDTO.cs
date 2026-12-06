namespace blazor_app.Models;

public class ResumeItemDTO
{
    public string Title { get; set; } = "";
    public string SubTitle { get; set; } = "";
    public string Period { get; set; } = "";
    public string Detail { get; set; } = ""; // Dòng phụ (vd: chuyên ngành), có thể để trống
    public string Description { get; set; } = ""; // Mô tả hoặc GPA
}

using System.ComponentModel.DataAnnotations;

namespace blazor_app.Models;

public class CustomerContactDTO
{
    [Required(ErrorMessage = "Full name must be at least 3 characters long.")]
    [MinLength(3, ErrorMessage = "Full name must be at least 3 characters long.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter a valid email address.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Phone number must be 10-12 digits.")]
    [RegularExpression("^[0-9]{10,12}$", ErrorMessage = "Phone number must be 10-12 digits.")]
    public string PhoneNumber { get; set; } = "";

    // Tùy chọn: RegularExpression bỏ qua chuỗi rỗng, còn MinLength thì không
    [RegularExpression(@"^[\s\S]{5,}$", ErrorMessage = "Address must be at least 5 characters long.")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Message must be at least 10 characters long.")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters long.")]
    public string Message { get; set; } = "";

    [Required(ErrorMessage = "Please select a service.")]
    public string Service { get; set; } = "";

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree before submitting.")]
    public bool AgreeTerms { get; set; }
}

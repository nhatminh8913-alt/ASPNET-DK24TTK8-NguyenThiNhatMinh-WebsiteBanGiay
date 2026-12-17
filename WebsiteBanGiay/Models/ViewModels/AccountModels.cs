using System.ComponentModel.DataAnnotations;

namespace WebsiteBanGiay.Models.ViewModels;

public static class InputRules
{
    public const string Required = "Vui lòng nhập {0}.";
    public const string Phone = "^0[0-9]{9}$";
    public const string PhoneError = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.";
    public const string PasswordLength = "Mật khẩu phải có từ 6 đến 100 ký tự.";
    public const string PasswordMismatch = "Mật khẩu nhập lại không khớp.";
}

public class EmailModel
{
    [Display(Name = "Email"), Required(ErrorMessage = InputRules.Required)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(150)]
    public string Email { get; set; } = "";
}

public class LoginModel : EmailModel
{
    [Display(Name = "Mật khẩu"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password), StringLength(100)]
    public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}

public class RegisterModel : EmailModel
{
    [Display(Name = "Họ và tên"), Required(ErrorMessage = InputRules.Required)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên phải có từ 2 đến 100 ký tự.")]
    public string FullName { get; set => field = value?.Trim() ?? ""; } = "";

    [Display(Name = "Số điện thoại"), Required(ErrorMessage = InputRules.Required)]
    [RegularExpression(InputRules.Phone, ErrorMessage = InputRules.PhoneError)]
    public string Phone { get; set; } = "";

    [Display(Name = "Mật khẩu"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = InputRules.PasswordLength)]
    public string Password { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = InputRules.PasswordMismatch)]
    public string ConfirmPassword { get; set; } = "";
}

public class NewPasswordModel
{
    [Display(Name = "Mật khẩu mới"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = InputRules.PasswordLength)]
    public string Password { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu mới"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = InputRules.PasswordMismatch)]
    public string ConfirmPassword { get; set; } = "";
}

public class ResetPasswordModel : NewPasswordModel
{
    public string? Token { get; set; }
}

public class ChangePasswordModel : NewPasswordModel
{
    [Display(Name = "Mật khẩu hiện tại"), Required(ErrorMessage = InputRules.Required), DataType(DataType.Password), StringLength(100)]
    public string OldPassword { get; set; } = "";
}

public class ProfileModel
{
    [Display(Name = "Họ và tên"), Required(ErrorMessage = InputRules.Required)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên phải có từ 2 đến 100 ký tự.")]
    public string FullName { get; set => field = value?.Trim() ?? ""; } = "";

    [Display(Name = "Số điện thoại"), Required(ErrorMessage = InputRules.Required)]
    [RegularExpression(InputRules.Phone, ErrorMessage = InputRules.PhoneError)]
    public string Phone { get; set; } = "";

    [Display(Name = "Địa chỉ"), StringLength(255)]
    public string? Address { get; set; }
}

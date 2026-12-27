using System.ComponentModel.DataAnnotations;

namespace CollectiveMemory.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required, DataType(DataType.Password), Display(Name = "Current password")]
        public string CurrentPassword { get; set; } = string.Empty;

        // Mirrors options.Password in Program.cs (Identity still enforces it) so the form can warn while typing.
        [Required, DataType(DataType.Password), Display(Name = "New password")]
        [RegularExpression(@"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z]).{10,}$",
            ErrorMessage = "Use at least 10 characters, with a digit, an upper-case and a lower-case letter.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Confirm new password")]
        [Compare(nameof(NewPassword), ErrorMessage = "The new passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace ASHRAF_BILET_8_PARTLAYIS.ViewModels.AccountViewModels
{
    public class RegisterVM
    {
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;
       
        [Required, DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

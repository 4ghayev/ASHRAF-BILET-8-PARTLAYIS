using System.ComponentModel.DataAnnotations;

namespace ASHRAF_BILET_8_PARTLAYIS.ViewModels.AccountViewModels
{
    public class LoginVM
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password{get;set; }= string.Empty;
        public bool RememberMe{get;set;}
    }
}

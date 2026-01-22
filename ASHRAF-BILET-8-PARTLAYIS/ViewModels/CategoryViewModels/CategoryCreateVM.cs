using System.ComponentModel.DataAnnotations;

namespace ASHRAF_BILET_8_PARTLAYIS.ViewModels.CategoryViewModels
{
    public class CategoryCreateVM
    {
        [Required]
        [MaxLength(64)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}

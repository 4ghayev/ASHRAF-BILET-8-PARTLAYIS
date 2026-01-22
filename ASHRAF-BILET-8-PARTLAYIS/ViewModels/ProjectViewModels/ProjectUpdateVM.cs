using System.ComponentModel.DataAnnotations;
using ASHRAF_BILET_8_PARTLAYIS.Models;

namespace ASHRAF_BILET_8_PARTLAYIS.ViewModels.ProjectViewModels
{
    public class ProjectUpdateVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(64)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        [Required]
        public int CategoryId { get; set; }
  
    }
}

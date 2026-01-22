using System.ComponentModel;

namespace ASHRAF_BILET_8_PARTLAYIS.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public Category Category { get; set; }
        public int CategoryId { get; set; }
    
    }
}

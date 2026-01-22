namespace ASHRAF_BILET_8_PARTLAYIS.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Project>? Projects { get; set; }
    }
}

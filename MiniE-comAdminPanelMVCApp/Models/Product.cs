using System.ComponentModel.DataAnnotations;

namespace MiniE_comAdminPanelMVCApp.Models
{
    public class Product
    {
        [Key]
        [Display(Name = "Product ID")]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        [Display(Name = "The Price")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "The Quantity")]
        public int Quantity { get; set; }
    }
}

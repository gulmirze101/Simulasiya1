

using System.ComponentModel.DataAnnotations;

namespace Simulation_1.ViewModel.ProductViewModels
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }
        [Required,MaxLength(100),MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        [Required, MaxLength(500), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        public IFormFile Image { get; set; }
        [Required, MaxLength(1000), MinLength(3)]
        public string ImageUrl { get; set; } = string.Empty;
        [Required, Range(0,5)]
        public int Rating { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}

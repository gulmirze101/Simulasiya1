using Simulation_1.Models.Common;

namespace Simulation_1.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }  
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

    }
}

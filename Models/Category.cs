using Simulation_1.Models.Common;

namespace Simulation_1.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }=string.Empty;
        public ICollection<Product> Products { get; set; } = [];
    }
}

using System.ComponentModel.DataAnnotations;

namespace Simulation_1.ViewModel.CategoryViewModels
{
    public class CategoryUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(100), MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}

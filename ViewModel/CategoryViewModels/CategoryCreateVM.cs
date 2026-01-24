using System.ComponentModel.DataAnnotations;

namespace Simulation_1.ViewModel.CategoryViewModels
{
    public class CategoryCreateVM
    {
        
        [Required, MaxLength(100), MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace HomeSimulation2.Areas.Admin.ViewModels.City
{
    public record UpdateCityVM
    {
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(25, ErrorMessage = "Name can't exceed 25 characters")]
        [MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
        public string Name { get; set; }
        public int Id {  get; set; }
    }
}

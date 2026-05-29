using System.ComponentModel.DataAnnotations;

namespace HomeSimulation2.Areas.Admin.ViewModels.Place
{
    public record UpdatePlaceVM
    {
        public int Id {  get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(50, ErrorMessage = "Name can't exceed 50 characters")]
        [MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "FullAdress is required...")]
        [StringLength(100, ErrorMessage = "FullAdress can't exceed 100 characters")]
        [MinLength(3, ErrorMessage = "FullAdress should contain at least 3 characters")]
        public string FullAdress { get; set; }
        [Required(ErrorMessage = "CityId is required...")]
        public int CityId { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}

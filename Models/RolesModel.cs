using System.ComponentModel.DataAnnotations;

namespace Project1.Models
{
    public class RolesModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name kiritilishi shart")]
        [MinLength(3, ErrorMessage = "Name kamida 3 ta belgidan iborat bo‘lishi kerak")]
        public string Name { get; set; }
    }
}

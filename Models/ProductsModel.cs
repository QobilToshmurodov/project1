using System.ComponentModel.DataAnnotations;

namespace Project1.Models
{
    public class ProductsModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name kiritilishi shart")]
        [MinLength(3, ErrorMessage = "Name kamida 3 ta belgidan iborat bo‘lishi kerak")]
        public string Name { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Narxi musbat bo‘lishi kerak")]
        public int Price { get; set; }

        public DateTime CreateDat { get; set; }
    }
}

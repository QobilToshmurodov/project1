using System.ComponentModel.DataAnnotations;

namespace Project1.Models
{
    public class UsersModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username kiritilishi shart")]
        [MinLength(3, ErrorMessage = "Username kamida 3 ta belgidan iborat bo‘lishi kerak")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Parol bo‘sh bo‘lmasligi kerak")]
        [MinLength(6, ErrorMessage = "Parol uzunligi kamida 6 ta bo‘lishi kerak")]
        public string PasswordHash { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "RoleId musbat bo‘lishi kerak")]
        public int? RoleId { get; set; }
    }

}

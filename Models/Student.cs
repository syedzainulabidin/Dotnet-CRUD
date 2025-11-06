using System.ComponentModel.DataAnnotations;

namespace Crud.Models
{
    public class Student
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email{ get; set; }
    }
}

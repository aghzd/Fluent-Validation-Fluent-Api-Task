using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.Models
{
    public class Student:BaseEntity
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public int Age { get; set; }
    }
}

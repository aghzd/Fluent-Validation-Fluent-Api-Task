using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.DTOs.Book
{
    public class BookCreateDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Genre { get; set; }
    }
}

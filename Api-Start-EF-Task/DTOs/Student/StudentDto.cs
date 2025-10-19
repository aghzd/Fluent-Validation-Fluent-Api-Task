using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Adress { get; set; }
        public int Age { get; set; }
    }
}

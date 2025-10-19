using Api_Start_EF_Task.DTOs.Teacher;

namespace Api_Start_EF_Task.DTOs.Education
{
    public class EducationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<TeacherDto> Teachers { get; set; }
    }
}

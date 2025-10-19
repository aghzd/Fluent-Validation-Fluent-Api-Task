namespace Api_Start_EF_Task.Models
{
    public class Education:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Teacher> Teachers { get; set; }
    }
}

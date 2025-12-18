namespace VisionBackend.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Subject { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }  
    }
}

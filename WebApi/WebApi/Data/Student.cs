namespace WebApi.Data
{
    public enum Gender
    {
        Male,
        Female,
        DoNotSpecify
    }

    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public Gender Gender { get; set; }
    }
}
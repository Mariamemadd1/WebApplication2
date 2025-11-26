namespace WebApplication2.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Names { get; set; }
        public string Address { get; set; }
        public string Img { get; set; }

        public static List<Student> StudentList = new List<Student>
    {
        new Student { Id = 1, Names = "Mariam Emad", Address = "Cairo", Img = "b.jpg" },
        new Student { Id = 2, Names = "Ahmed Ali", Address = "Giza", Img = "d.jpg" }
    };
    }

}

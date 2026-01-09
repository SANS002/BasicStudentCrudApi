using System.ComponentModel.DataAnnotations;

namespace BasicStudentCrudApi.Models
{
    public class StudentModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public int Age { get; set; }
        public string Grade { get; set; }
    }
}

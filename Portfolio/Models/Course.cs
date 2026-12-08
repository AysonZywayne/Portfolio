using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    // One Course object holds one row of course
    public class Course
    {
        public long CourseId { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]{2,5}-[A-Z0-9]{2,6}$", ErrorMessage = "Format must be like IT-DBMS or CS-101.")]
        public string CourseCode { get; set; } = "";

        [Required]
        public string CourseTitle { get; set; } = "";

        [Range(1, 10, ErrorMessage = "Units must be between 1 and 10.")]
        public int Units { get; set; } = 3;

        [Required]
        public string TermTaken { get; set; } = "";
    }
}

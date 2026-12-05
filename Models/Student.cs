using System.ComponentModel.DataAnnotations;
namespace StudentHobbyApi.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string CollegeProgram {  get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string YearInProgram {  get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string FavoriteMajorCourse {  get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string FavoriteElectiveCourse {  get; set; } = string.Empty;

    }
}
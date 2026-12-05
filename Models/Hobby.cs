using System.ComponentModel.DataAnnotations;
namespace StudentHobbyApi.Models
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string HobbyName { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        
        [Range(0, 168)]
        public int HoursPerWeek { get; set; } 
        [Required]
        [MaxLength(50)]
        public string SkillLevel { get; set; } = string.Empty;
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

    }
}
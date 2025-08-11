using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EFCore.Session01.Models
{
    internal class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }

        [Required]
        [Column(TypeName = "varchar")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Phone]
        [MaxLength(20)]
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber  { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? BirthDate  { get; set; }
    }
}

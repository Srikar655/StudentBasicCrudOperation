using System.ComponentModel.DataAnnotations;

namespace StudentDemoProjectFileUpload_Download.DTOS
{
    public record StudentDto
    (
        int Id,

        [Required]
        [StringLength(50)]
        string FirstName,

        [Required]
        [StringLength(50)]
        string LastName,

        [Required]
        [EmailAddress]
        [StringLength(100)]
        string Email,

        [Required]
        DateTime DateOfBirth,

        [Required]
        DateTime EnrollmentDate,
        [Required]
        [StringLength(20)]
        string PhoneNumber,

        [Required]
        [StringLength(50)]
        string FatherName,

        [Required]
        [Phone]
        string FatherPhoneNumber,

        [StringLength(200)]
        [Required]
        string Address,
        string? ProfilePictureUrl
    );
}

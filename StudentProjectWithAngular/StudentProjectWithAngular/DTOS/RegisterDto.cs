using System.ComponentModel.DataAnnotations;

namespace StudentProjectWithAngular.DTOS
{
    public record RegisterDto([Required] string Username, [Required][EmailAddress] string Email,[Required][Phone] string PhoneNumber, [Required] string Password);
}

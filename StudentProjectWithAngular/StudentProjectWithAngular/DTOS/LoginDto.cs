using System.ComponentModel.DataAnnotations;

namespace StudentProjectWithAngular.DTOS
{
    public record LoginDto([Required] string Username, [Required] string Password);
}

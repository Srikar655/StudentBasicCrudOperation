using System.ComponentModel.DataAnnotations;

namespace StudentProjectWIthReact.DTOS
{
    public record LoginDto([Required] string Username, [Required] string Password);
}

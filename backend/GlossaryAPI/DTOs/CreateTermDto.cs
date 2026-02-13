using System.ComponentModel.DataAnnotations;

namespace GlossaryAPI.DTOs
{
    public class CreateTermDto
    {
        [Required(ErrorMessage = "Term is required.")]
        public string Term { get; set; }

        [Required(ErrorMessage = "Definition is required.")]
        public string Definition { get; set; }
    }

}


using System.ComponentModel.DataAnnotations;

namespace SharedWorkspace.Api.DTOs
{
    public class CreateDocumentDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
    }
}

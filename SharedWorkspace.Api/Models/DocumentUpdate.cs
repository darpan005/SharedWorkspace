
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedWorkspace.Api.Models
{
    public class DocumentUpdate
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid DocumentId { get; set; }

        [ForeignKey(nameof(DocumentId))]
        public Document? Document { get; set; }

        [Required]
        public byte[] UpdateData { get; set; } = Array.Empty<byte>();

        [Required]
        [MaxLength(100)]
        public string EditorId { get; set; } = string.Empty;

        [MaxLength(20)]
        public string EditorType { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

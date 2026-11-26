
using SharedWorkspace.Api.DTOs;

namespace SharedWorkspace.Api.Interfaces
{
    public interface IDocumentService
    {
        Task<List<DocumentResponseDto>> GetAllDocumentsAsync();

        Task<DocumentResponseDto?> GetDocumentByIdAsync(Guid id);

        Task<DocumentResponseDto> CreateDocumentAsync(
            CreateDocumentDto dto);

        Task<DocumentResponseDto?> UpdateDocumentAsync(
            Guid id,
            UpdateDocumentDto dto);

        Task<bool> DeleteDocumentAsync(Guid id);
    }
}

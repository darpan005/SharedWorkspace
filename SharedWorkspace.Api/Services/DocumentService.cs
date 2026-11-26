
using Microsoft.EntityFrameworkCore;
using SharedWorkspace.Api.Data;
using SharedWorkspace.Api.DTOs;
using SharedWorkspace.Api.Interfaces;
using SharedWorkspace.Api.Models;

namespace SharedWorkspace.Api.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;

        public DocumentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: All Documents
        public async Task<List<DocumentResponseDto>> GetAllDocumentsAsync()
        {
            var documents = await _context.Documents
                .AsNoTracking()
                .Select(d => new DocumentResponseDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                })
                .ToListAsync();

            return documents;
        }

        // GET: Document By ID
        public async Task<DocumentResponseDto?> GetDocumentByIdAsync(Guid id)
        {
            var document = await _context.Documents
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DocumentResponseDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                })
                .FirstOrDefaultAsync();

            return document;
        }

        // POST: Create Document
        public async Task<DocumentResponseDto> CreateDocumentAsync(
            CreateDocumentDto dto)
        {
            var document = new Document
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Documents.AddAsync(document);

            await _context.SaveChangesAsync();

            return new DocumentResponseDto
            {
                Id = document.Id,
                Title = document.Title,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            };
        }

        // PUT: Update Document
        public async Task<DocumentResponseDto?> UpdateDocumentAsync(
            Guid id,
            UpdateDocumentDto dto)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return null;
            }

            document.Title = dto.Title;
            document.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new DocumentResponseDto
            {
                Id = document.Id,
                Title = document.Title,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            };
        }

        // DELETE: Delete Document
        public async Task<bool> DeleteDocumentAsync(Guid id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return false;
            }

            _context.Documents.Remove(document);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

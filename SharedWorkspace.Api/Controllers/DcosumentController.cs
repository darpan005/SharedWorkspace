
using Microsoft.AspNetCore.Mvc;
using SharedWorkspace.Api.DTOs;
using SharedWorkspace.Api.Interfaces;

namespace SharedWorkspace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        // GET: api/documents
        [HttpGet]
        public async Task<IActionResult> GetAllDocuments()
        {
            var documents = await _documentService.GetAllDocumentsAsync();

            return Ok(documents);
        }

        // GET: api/documents/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            var document = await _documentService.GetDocumentByIdAsync(id);

            if (document == null)
            {
                return NotFound("Document not found.");
            }

            return Ok(document);
        }

        // POST: api/documents
        [HttpPost]
        public async Task<IActionResult> CreateDocument(
            [FromBody] CreateDocumentDto dto)
        {
            var document = await _documentService.CreateDocumentAsync(dto);

            return CreatedAtAction(
                nameof(GetDocumentById),
                new { id = document.Id },
                document
            );
        }

        // PUT: api/documents/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateDocument(
            Guid id,
            [FromBody] UpdateDocumentDto dto)
        {
            var document = await _documentService.UpdateDocumentAsync(id, dto);

            if (document == null)
            {
                return NotFound("Document not found.");
            }

            return Ok(document);
        }

        // DELETE: api/documents/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var result = await _documentService.DeleteDocumentAsync(id);

            if (!result)
            {
                return NotFound("Document not found.");
            }

            return NoContent();
        }
    }
}

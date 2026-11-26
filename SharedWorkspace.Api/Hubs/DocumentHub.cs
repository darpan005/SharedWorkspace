
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SharedWorkspace.Api.Data;
using SharedWorkspace.Api.Models;

namespace SharedWorkspace.Api.Hubs
{
    public class DocumentHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public DocumentHub(ApplicationDbContext context)
        {
            _context = context;
        }

        // Join a specific document group
        public async Task JoinDocument(Guid documentId)
        {
            var documentExists = await _context.Documents
                .AnyAsync(d => d.Id == documentId);

            if (!documentExists)
            {
                throw new HubException("Document not found.");
            }

            string groupName = $"document-{documentId}";

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                groupName
            );

            await Clients.Caller.SendAsync(
                "JoinedDocument",
                documentId
            );
        }

        // Leave a document group
        public async Task LeaveDocument(Guid documentId)
        {
            string groupName = $"document-{documentId}";

            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                groupName
            );
        }

        // Receive and broadcast collaborative editing updates
        public async Task SendUpdate(
            Guid documentId,
            byte[] updateData,
            string editorId,
            string editorType = "Human")
        {
            if (updateData == null || updateData.Length == 0)
            {
                throw new HubException("Update data cannot be empty.");
            }

            if (updateData.Length > 1024 * 1024)
            {
                throw new HubException("Update size exceeds 1 MB.");
            }

            if (string.IsNullOrWhiteSpace(editorId) ||
                editorId.Length > 100)
            {
                throw new HubException("Invalid editor ID.");
            }

            if (editorType != "Human" && editorType != "AI")
            {
                throw new HubException("Invalid editor type.");
            }

            var documentExists = await _context.Documents
                .AnyAsync(d => d.Id == documentId);

            if (!documentExists)
            {
                throw new HubException("Document not found.");
            }

            // Save editing update in PostgreSQL
            var update = new DocumentUpdate
            {
                Id = Guid.NewGuid(),
                DocumentId = documentId,
                UpdateData = updateData,
                EditorId = editorId,
                EditorType = editorType,
                CreatedAt = DateTime.UtcNow
            };

            await _context.DocumentUpdates.AddAsync(update);

            await _context.SaveChangesAsync();

            // Broadcast update to other connected users
            string groupName = $"document-{documentId}";

            await Clients.OthersInGroup(groupName)
                .SendAsync(
                    "ReceiveUpdate",
                    updateData,
                    editorId,
                    editorType
                );
        }
    }
}

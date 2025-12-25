using Stateless.Web.Enums;
using Stateless.Web.Models;
using System;

namespace Stateless.Web.Services
{
    public class DocumentWorkflowService
    {
        private readonly AppDbContext _db;

        public DocumentWorkflowService(AppDbContext db)
        {
            _db = db;
        }

        public async Task MoveAsync(int id, DocumentTrigger trigger, string username, string notes = null)
        {
            var doc = await _db.Documents.FindAsync(id);

            if (doc == null) throw new Exception("Document not found");

            var oldState = Enum.Parse<DocumentState>(doc.State);
            var machine = new StateMachine<DocumentState, DocumentTrigger>(oldState);

            Configure(machine);

            machine.Fire(trigger);

            // Save new state
            doc.State = machine.State.ToString();
            doc.UpdatedAt = DateTime.Now;

            // Save history
            _db.DocumentStateHistories.Add(new DocumentStateHistory
            {
                DocumentId = id,
                OldState = oldState.ToString(),
                NewState = machine.State.ToString(),
                Trigger = trigger.ToString(),
                ChangedBy = username,
                Notes = notes,
                ChangedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();
        }

        private void Configure(StateMachine<DocumentState, DocumentTrigger> machine)
        {
            machine.Configure(DocumentState.Draft)
                .Permit(DocumentTrigger.SubmitForReview, DocumentState.UnderReview);

            machine.Configure(DocumentState.UnderReview)
                .Permit(DocumentTrigger.Approve, DocumentState.Approved)
                .Permit(DocumentTrigger.Reject, DocumentState.Rejected)
                .Permit(DocumentTrigger.Revise, DocumentState.Revised);
        }
    }
}

using Stateless.Web.Enums;

namespace Stateless.Web.Workflow
{
    public class DocumentWorkflow
    {
        public StateMachine<DocumentState, DocumentTrigger> Machine { get; }

        public DocumentWorkflow(DocumentState initialState)
        {
            Machine = new StateMachine<DocumentState, DocumentTrigger>(initialState);

            Configure();
        }

        private void Configure()
        {
            // Draft → UnderReview
            Machine.Configure(DocumentState.Draft)
                .Permit(DocumentTrigger.SubmitForReview, DocumentState.UnderReview);

            // UnderReview → Approved / Rejected / Revised
            Machine.Configure(DocumentState.UnderReview)
                .Permit(DocumentTrigger.Approve, DocumentState.Approved)
                .Permit(DocumentTrigger.Reject, DocumentState.Rejected)
                .Permit(DocumentTrigger.Revise, DocumentState.Revised)
                .OnEntry(() => Console.WriteLine("Document is under review"));
        }
    }
}

namespace Stateless.Web.Enums
{
    public enum DocumentState
    {
        Draft,          // 1. Created
        UnderReview,    // 2. Review stage
        Approved,
        Rejected,
        Revised         // Returned for revision
    }

    public enum DocumentTrigger
    {
        SubmitForReview,    // Draft → UnderReview
        Approve,            // UnderReview → Approved
        Reject,             // UnderReview → Rejected
        Revise              // UnderReview → Revised
    }
}

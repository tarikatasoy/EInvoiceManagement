namespace EInvoiceManagement.Data.Entities
{
    public class StepExecution : BaseEntity
    {
        public int InvoiceId { get; set; } // Hangi faturaya ait
        public string StepName { get; set; } // Hangi adım 
        public string Status { get; set; } // Success, Failed
        public string? ErrorMessage { get; set; }
        public DateTime? CompletedDate { get; set; }

        // İlişkiler
        public Invoice Invoice { get; set; }
    }
}

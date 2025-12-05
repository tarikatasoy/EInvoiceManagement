namespace EInvoiceManagement.Data.Entities
{
    public class Invoice : BaseEntity
    {
        public string Vkn { get; set; }
        public string SupplierName { get; set; }
        public string CustomerName { get; set; } 
        public string CustomerVkn { get; set; } 
        public DateTime InvoiceDate { get; set; } 
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // Waiting, Processing, Completed
        public string DocumentId { get; set; } // UUID

        // ÖNEMLİ: Oluşan XML'i burada saklayacağız ki sonradan görüntüleyebilelim
        public string? UblXmlContent { get; set; }
    }
}
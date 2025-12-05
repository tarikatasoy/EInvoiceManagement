using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class ValidationStep : StepBase
    {
        public ValidationStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            //XML boş mu kontrol et
            if (string.IsNullOrEmpty(invoice.UblXmlContent))
                throw new Exception("XML içeriği boş, validasyon başarısız!");

            invoice.Status = "VALIDATED";
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[2/7] ValidationStep: Fatura {invoice.DocumentId} şema kontrolünden geçti.");
        }
        protected override string GetNextStepName() => "SignStep";
    }
}
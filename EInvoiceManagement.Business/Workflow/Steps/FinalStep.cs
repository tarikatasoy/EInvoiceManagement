using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class FinalStep : StepBase
    {
        public FinalStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            invoice.Status = "COMPLETED"; // İşlem Başarılı
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[7/7] FinalStep: Süreç başarıyla tamamlandı. Fatura No: {invoice.DocumentId}");
        }

        protected override string GetNextStepName() => null;
    }
}
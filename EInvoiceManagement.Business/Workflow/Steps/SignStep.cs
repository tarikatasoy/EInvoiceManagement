using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class SignStep : StepBase
    {
        public SignStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            //İmzalama işlemi
            await Task.Delay(500);

            invoice.Status = "SIGNED";
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[3/7] SignStep: Fatura {invoice.DocumentId} imzalandı.");
        }
        protected override string GetNextStepName() => "EnvelopeStep";
    }
}
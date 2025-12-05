using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class EnvelopeStep : StepBase
    {
        public EnvelopeStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            invoice.Status = "ENVELOPED";
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[4/7] EnvelopeStep: Fatura zarflandı (SBD).");
        }
        protected override string GetNextStepName() => "SendToGibStep";
    }
}
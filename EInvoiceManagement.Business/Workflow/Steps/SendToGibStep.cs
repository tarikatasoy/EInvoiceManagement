using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class SendToGibStep : StepBase
    {
        public SendToGibStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            //GİB'e gönderim
            await Task.Delay(1000);

            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            invoice.Status = "SENT_TO_GIB";
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[5/7] SendToGibStep: Fatura GİB'e postalandı.");
        }
        protected override string GetNextStepName() => "GetResponseStep";
    }
}
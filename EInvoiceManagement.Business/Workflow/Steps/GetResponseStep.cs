using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class GetResponseStep : StepBase
    {
        public GetResponseStep(IUnitOfWork uow) : base(uow) { }

        protected override async Task Process(int invoiceId)
        {
            await Task.Delay(1000); // Yanıt bekleme süresi

            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            //Başarılı yanıt (1300)
            invoice.Status = "GIB_RESPONSE_RECEIVED";
            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[6/7] GetResponseStep: GİB'den başarılı yanıtı döndü.");
        }
        protected override string GetNextStepName() => "FinalStep";
    }
}
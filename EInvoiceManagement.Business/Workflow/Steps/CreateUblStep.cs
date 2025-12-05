using EInvoiceManagement.Business.Services;
using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.Data.Entities;
using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.Business.Workflow.Steps
{
    public class CreateUblStep : StepBase
    {
        private readonly IUblGeneratorService _ublGenerator;

        public CreateUblStep(IUnitOfWork uow, IUblGeneratorService ublGenerator) : base(uow)
        {
            _ublGenerator = ublGenerator;
        }

        protected override async Task Process(int invoiceId)
        {
            var repo = _uow.Repository<Invoice>();
            var invoice = await repo.GetByIdAsync(invoiceId);

            if (invoice == null)
            {
                throw new Exception($"Fatura bulunamadı! Id: {invoiceId}");
            }

            // XML Üret
            string xml = _ublGenerator.GenerateInvoiceXml(invoice);

            invoice.UblXmlContent = xml;
            invoice.Status = "UBL_CREATED";

            repo.Update(invoice);
            await _uow.CommitAsync();

            Console.WriteLine($"[1/7] CreateUblStep: Fatura {invoice.DocumentId} için XML oluşturuldu.");
        }

        protected override string GetNextStepName()
        {
            return "ValidationStep";
        }
    }
}
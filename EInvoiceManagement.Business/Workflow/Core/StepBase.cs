using EInvoiceManagement.Business.RabbitMQ;
using EInvoiceManagement.Data.Entities;
using EInvoiceManagement.DataAccess.Abstract;
using EInvoiceManagement.DataAccess.Concrete;

namespace EInvoiceManagement.Business.Workflow.Core
{
    public abstract class StepBase
    {
        protected readonly IUnitOfWork _uow;

        public StepBase(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task ExecuteAsync(int invoiceId)
        {
            try
            {
                // 1. Log Başlangıç
                await LogStep(invoiceId, "Started", null);

                // 2. Asıl iş mantığını çalıştır (Abstract method)
                await Process(invoiceId);

                // 3. Log Bitiş
                await LogStep(invoiceId, "Success", null);

                // 4. Sonraki Adımı Tetikle
                var nextStep = GetNextStepName();
                if (!string.IsNullOrEmpty(nextStep))
                {
                    RabbitMqPublisher.Instance.Publish(nextStep, new { InvoiceId = invoiceId });
                }
            }
            catch (Exception ex)
            {
                await LogStep(invoiceId, "Failed", ex.Message);
                //tekrar dene ekleyebilirim
            }
        }

        private async Task LogStep(int invoiceId, string status, string? error)
        {
            var log = new StepExecution
            {
                InvoiceId = invoiceId,
                StepName = this.GetType().Name,
                Status = status,
                ErrorMessage = error,
                CompletedDate = status == "Success" ? DateTime.Now : null
            };
            await _uow.Repository<StepExecution>().AddAsync(log);
            await _uow.CommitAsync();
        }

        protected abstract Task Process(int invoiceId);
        protected abstract string GetNextStepName();
    }
}
using EInvoiceManagement.Business.Services;
using EInvoiceManagement.Business.Workflow.Core;
using EInvoiceManagement.Business.Workflow.Steps;
using EInvoiceManagement.DataAccess.Abstract;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace EInvoiceManagement.API.BackgroundServices
{
    public class WorkflowWorkerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        private readonly string[] _queues = {
            "CreateUblStep",
            "ValidationStep",
            "SignStep",
            "EnvelopeStep",
            "SendToGibStep",
            "GetResponseStep",
            "FinalStep"
        };

        public WorkflowWorkerService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory() { HostName = "localhost", DispatchConsumersAsync = true };

            IConnection connection = null;
            IModel channel = null;

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    connection = factory.CreateConnection();
                    channel = connection.CreateModel();
                    Console.WriteLine("[RabbitMQ] Bağlantı sağlandı.");
                    break;
                }
                catch
                {
                    Console.WriteLine("[RabbitMQ] Bağlanılamadı, tekrar deneniyor...");
                    await Task.Delay(3000, stoppingToken);
                }
            }

            if (connection == null) return;

            foreach (var queue in _queues)
            {
                channel.QueueDeclare(queue: queue, durable: true, exclusive: false, autoDelete: false, arguments: null);

                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.Received += async (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);

                        var data = JsonSerializer.Deserialize<JsonElement>(message);

                        if (data.TryGetProperty("InvoiceId", out var invoiceIdProp))
                        {
                            int invoiceId = invoiceIdProp.GetInt32();
                            await ProcessStep(queue, invoiceId);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[HATA] Mesaj işlenirken hata oluştu: {ex.Message}");
                    }
                };

                channel.BasicConsume(queue: queue, autoAck: true, consumer: consumer);
            }

            while (!stoppingToken.IsCancellationRequested) await Task.Delay(1000, stoppingToken);
        }

        private async Task ProcessStep(string stepName, int invoiceId)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                StepBase step = null;

                switch (stepName)
                {
                    case "CreateUblStep":
                        var ublGen = scope.ServiceProvider.GetRequiredService<IUblGeneratorService>();
                        step = new CreateUblStep(uow, ublGen);
                        break;
                    case "ValidationStep": step = new ValidationStep(uow); break;
                    case "SignStep": step = new SignStep(uow); break;
                    case "EnvelopeStep": step = new EnvelopeStep(uow); break;
                    case "SendToGibStep": step = new SendToGibStep(uow); break;
                    case "GetResponseStep": step = new GetResponseStep(uow); break;
                    case "FinalStep": step = new FinalStep(uow); break;
                }

                if (step != null)
                {
                    await step.ExecuteAsync(invoiceId);
                }
            }
        }
    }
}
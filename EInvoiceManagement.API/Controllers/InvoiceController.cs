using EInvoiceManagement.Business.RabbitMQ;
using EInvoiceManagement.Business.Services;
using EInvoiceManagement.Data.Entities;
using EInvoiceManagement.DataAccess.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace EInvoiceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IRedisCacheService _redis;

        public InvoiceController(IUnitOfWork uow, IRedisCacheService redis)
        {
            _uow = uow;
            _redis = redis;
        }

        // FATURA GÖNDERME
        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] Invoice invoice)
        {
            // Default değerler
            invoice.Status = "Waiting";
            invoice.DocumentId = "FAT-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);
            invoice.CreatedDate = DateTime.Now;

            await _uow.Repository<Invoice>().AddAsync(invoice);
            await _uow.CommitAsync();

            await _redis.SetAsync($"invoice_status_{invoice.Id}", "Waiting", TimeSpan.FromMinutes(30));

            // İlk adımı tetikle
            RabbitMqPublisher.Instance.Publish("CreateUblStep", new { InvoiceId = invoice.Id });

            return Ok(new
            {
                Message = "Fatura süreci başlatıldı.",
                InvoiceId = invoice.Id,
                TrackingId = invoice.DocumentId,
                TrackingUrl = $"/api/invoice/{invoice.Id}/status"
            });
        }

        // DURUM SORGULAMA
        [HttpGet("{id}/status")]
        public async Task<IActionResult> GetInvoiceStatus(int id)
        {
            var statusFromCache = await _redis.GetAsync<string>($"invoice_status_{id}");
            if (!string.IsNullOrEmpty(statusFromCache))
                return Ok(new { Source = "Redis", Status = statusFromCache });

            var invoice = await _uow.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null) return NotFound("Fatura bulunamadı.");

            return Ok(new { Source = "DB", Status = invoice.Status });
        }

        // XML GÖRÜNTÜLEME (İstediğin özellik)
        [HttpGet("{id}/xml")]
        public async Task<IActionResult> GetInvoiceXml(int id)
        {
            var invoice = await _uow.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null) return NotFound("Fatura bulunamadı.");

            if (string.IsNullOrEmpty(invoice.UblXmlContent))
                return BadRequest("Fatura henüz XML oluşturma adımını tamamlamadı.");

            // Tarayıcıda güzel gözüksün diye XML formatında dönüyoruz
            return Content(invoice.UblXmlContent, "application/xml");
        }
    }
}
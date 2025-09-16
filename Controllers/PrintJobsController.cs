using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using PrintjobAPI.Models;

namespace PrintjobAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrintJobsController : ControllerBase
    {
        private readonly ServiceBusSender _sender;
        private readonly ILogger<PrintJobsController> _logger;

        public PrintJobsController(ServiceBusSender sender, ILogger<PrintJobsController> logger)
        {
            _sender = sender;
            _logger = logger;
        }


        [HttpPost]
        public async Task<IActionResult> Enqueue([FromBody] PrintJobRequestDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var jobId = Guid.NewGuid();
            var messagePayload = JsonSerializer.Serialize(new
            {
                JobId = jobId,
                dto.Email,
                dto.PrintBody,
                CreatedAt = DateTimeOffset.UtcNow
            });

            var message = new ServiceBusMessage(messagePayload)
            {
                MessageId = jobId.ToString(),
                ContentType = "application/json"
            };

            try
            {
                await _sender.SendMessageAsync(message);
                _logger.LogInformation("Enqueued print job {JobId}", jobId);
                return Accepted(new { jobId, message = "Print job accepted" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue print job {JobId}", jobId);
                return StatusCode(500, "Failed to enqueue print job");
            }
        }
    }
}

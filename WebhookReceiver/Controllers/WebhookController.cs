using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebhookReceiver.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> ReceiveWebhook()
        {
            // Read raw request body (JSON)
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            // Log it to the console (for debugging)
            Console.WriteLine("📩 Webhook received:");
            Console.WriteLine(body);

            // Optionally parse JSON to an object
            try
            {
                var json = JsonDocument.Parse(body);
                var eventType = json.RootElement.GetProperty("event").GetString();
                Console.WriteLine($"Event type: {eventType}");
            }
            catch
            {
                Console.WriteLine("Could not parse JSON body");
            }

            // Always respond with 2xx so the sender knows it succeeded
            return Ok(new { status = "received" });
        }
    }
}

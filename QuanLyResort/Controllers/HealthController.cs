using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuanLyResort.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
  private readonly IConfiguration _configuration;

  public HealthController(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  [HttpGet]
  public IActionResult Get()
  {
    var vietQrAccount = _configuration["VietQR:BankAccountNumber"]
                     ?? _configuration["SePay:BankAccountNumber"];
    var sePayAccount = _configuration["SePay:BankAccountNumber"];

    return Ok(new
    {
      status = "healthy",
      timestamp = DateTime.UtcNow,
      payment = new
      {
        vietQrConfigured = !string.IsNullOrEmpty(vietQrAccount),
        sePayConfigured = !string.IsNullOrEmpty(sePayAccount),
        webhookEndpoint = "/api/simplepayment/webhook"
      }
    });
  }
}

using Microsoft.AspNetCore.Mvc;

namespace Kurt.Website.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IEmailService _email;
    private readonly ILogger<ContactController> _logger;

    public ContactController(IEmailService email, ILogger<ContactController> logger)
    {
        _email  = email;
        _logger = logger;
    }

    // POST /api/contact
    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody] ContactRequest req,
        CancellationToken ct)
    {
        // Validação automática via DataAnnotations
        if (!ModelState.IsValid)
        {
            var erros = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            return BadRequest(new { error = string.Join(" ", erros) });
        }

        try
        {
            await _email.SendContactEmailAsync(req, ct);
            _logger.LogInformation("Contacto recebido de {Email} | newsletter={N}",
                req.Email, req.Newsletter);

            return Ok(new ApiResponse(true, "Mensagem enviada com sucesso."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao processar contacto de {Email}", req.Email);
            return StatusCode(500, new { error = "Erro interno. Tenta de novo mais tarde." });
        }
    }
}

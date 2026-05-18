using System.ComponentModel.DataAnnotations;

namespace Kurt.Website;

/// <summary>
/// Dados enviados pelo formulário de contacto / newsletter.
/// </summary>
public class ContactRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Mensagem { get; set; }

    /// <summary>Verdadeiro se o utilizador quer ser notificado no lançamento.</summary>
    public bool Newsletter { get; set; }
}

/// <summary>Resposta genérica da API.</summary>
public record ApiResponse(bool Success, string Message);

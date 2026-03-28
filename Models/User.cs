using System.ComponentModel.DataAnnotations;

namespace FinancesApi.Models;

public class User
{
    public int Id { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    // Añadimos una fecha de creación, buena práctica en finanzas
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
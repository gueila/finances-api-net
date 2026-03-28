using FinancesApi.Models;
using FinancesApi.DTOs;

namespace FinancesApi.Services;

public interface IAuthService
{
    Task<User?> RegisterAsync(RegisterRequestDto dto);
    Task<string?> LoginAsync(LoginRequestDto dto); // Devolverá un mensaje o token
}

using FinancesApi.Services;
using FinancesApi.DTOs;

namespace FinancesApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", async (RegisterRequestDto dto, IAuthService auth) =>
        {
            var user = await auth.RegisterAsync(dto);
            return user is not null ? Results.Ok("Usuario creado") : Results.BadRequest("Error al registrar");
        });

        group.MapPost("/login", async (LoginRequestDto dto, IAuthService auth) =>
        {
            var result = await auth.LoginAsync(dto);
            return result is not null ? Results.Ok(new { Message = result }) : Results.Unauthorized();
        });
    }
}

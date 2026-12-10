using Financas.Api.Data;
using Financas.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Financas.Api.Endpoints;

public static class LancamentoEndpoints
{
    public static void MapLancamentoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/lancamentos");

        group.MapPost("/", async (Lancamento lancamento, AppDbContext db) =>
        {
            db.Lancamentos.Add(lancamento);
            await db.SaveChangesAsync();
            return Results.Created($"/lancamentos/{lancamento.Id}", lancamento);
        });

        group.MapGet("/", async (AppDbContext db) =>
        {
            var lancamentos = await db.Lancamentos.AsNoTracking().ToListAsync();
            return Results.Ok(lancamentos);
        });
    }
}
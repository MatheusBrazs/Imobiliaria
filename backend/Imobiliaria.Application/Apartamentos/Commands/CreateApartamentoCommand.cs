using Imobiliaria.Application.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;

namespace Imobiliaria.Application.Apartamentos.Commands;

public record CreateApartamentoCommand(string Numero, string Bloco) : IRequest<Result<Apartamento>>;

public class CreateApartamentoHandler : IRequestHandler<CreateApartamentoCommand, Result<Apartamento>>
{
    private readonly ApplicationDbContext _context;

    public CreateApartamentoHandler(ApplicationDbContext context) => _context = context;

    public async Task<Result<Apartamento>> Handle(CreateApartamentoCommand request, CancellationToken cancellationToken)
    {
        var apto = new Apartamento { Numero = request.Numero, Bloco = request.Bloco };

        _context.Apartamentos.Add(apto);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Apartamento>.Ok(apto);
    }
}

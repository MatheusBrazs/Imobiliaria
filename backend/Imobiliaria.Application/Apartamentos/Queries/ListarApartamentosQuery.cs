using Imobiliaria.Application.Apartamentos.Commands;
using MediatR;

namespace Imobiliaria.Application.Apartamentos.Queries;

public record ListarApartamentosQuery() : IRequest<IEnumerable<ApartamentoDto>>;

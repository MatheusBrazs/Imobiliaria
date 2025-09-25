using Imobiliaria.Application.Clientes.Commands;
using MediatR;

namespace Imobiliaria.Application.Clientes.Queries;

public record ListarClientesQuery() : IRequest<IEnumerable<ClienteDto>>;

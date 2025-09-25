using Imobiliaria.Application.Base;
using MediatR;

namespace Imobiliaria.Application.Clientes.V1.Commands;

public class CriarClienteCommand : CommandBase<CriarClienteCommand>
{
    public string Nome { get; }
    public string Email { get; }
    public string Cpf { get; }
}
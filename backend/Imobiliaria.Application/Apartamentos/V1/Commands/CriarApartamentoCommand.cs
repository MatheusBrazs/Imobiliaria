using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands;

public class CriarApartamentoCommand : CommandBase<CriarApartamentoCommand>
{
    public int Numero { get; }
    public string Bloco { get; }
}
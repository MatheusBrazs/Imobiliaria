using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;

public class AtualizarApartamentoCommand : CommandBase<AtualizarApartamentoCommand>
{
    public Guid Id { get; }
    public int Numero { get; }
    public string Bloco { get; }

    public AtualizarApartamentoCommand(Guid id, int numero, string bloco)
    {
        Id = id;
        Numero = numero;
        Bloco = bloco;
    }
}
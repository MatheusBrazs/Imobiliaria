using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Criar;

public class CriarApartamentoCommand : CommandBase<CriarApartamentoCommand>
{
    public int Numero { get; }
    public string Bloco { get; }

    public CriarApartamentoCommand(int numero, string bloco)
    {
        Numero = numero;
        Bloco = bloco;
    }
}
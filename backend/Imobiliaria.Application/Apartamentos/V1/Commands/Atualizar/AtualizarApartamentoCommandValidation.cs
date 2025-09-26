using FluentValidation;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Application.Base.Extension;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;

public class AtualizarApartamentoCommandValidation : AbstractValidator<AtualizarApartamentoCommand>
{
    public AtualizarApartamentoCommandValidation()
    {
        RuleFor(r => r)
            .NotNull()
            .WithErrorCatalog(ErrorCatalog.Apartamento.RequestInvalida);

        RuleFor(r => r.Id)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.IdInvalido);

        RuleFor(r => r.Numero)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.NumeroInvalido);

        RuleFor(r => r.Bloco)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.BlocoInvalido);
    }
}

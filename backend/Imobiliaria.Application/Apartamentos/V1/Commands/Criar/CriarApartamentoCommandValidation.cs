using FluentValidation;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Application.Base.Extension;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Criar;

public class CriarApartamentoCommandValidation : AbstractValidator<CriarApartamentoCommand>
{
    public CriarApartamentoCommandValidation()
    {
        RuleFor(r => r)
            .NotNull()
            .WithErrorCatalog(ErrorCatalog.Apartamento.RequestInvalida);

        RuleFor(r => r.Numero)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.NumeroInvalido);

        RuleFor(r => r.Bloco)
            .NotEmpty()
            .MaximumLength(10)
            .WithErrorCatalog(ErrorCatalog.Apartamento.BlocoInvalido);
    }
}

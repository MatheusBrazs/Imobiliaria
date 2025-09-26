using FluentValidation;
using Imobiliaria.Application.Apartamentos.V1.Commands;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Application.Base.Extension;

namespace Template.Application.Value.V1.Commands.Create;

public class CriarApartamentoCommandValidation : AbstractValidator<CriarApartamentoCommand>
{
    public CriarApartamentoCommandValidation()
    {
        RuleFor(r => r)
            .NotNull()
            .WithErrorCatalog(ErrorCatalog.Apartamento.RequestInvalida);

        RuleFor(r => r.Numero)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.NumeroIsNullOrEmpty);

        RuleFor(r => r.Bloco)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Apartamento.BlocoIsNullOrEmpty);
    }
}

using FluentValidation;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Application.Base.Extension;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;

public class AtualizarClienteCommandValidation : AbstractValidator<AtualizarClienteCommand>
{
    public AtualizarClienteCommandValidation()
    {
        RuleFor(r => r)
            .NotNull()
            .WithErrorCatalog(ErrorCatalog.Cliente.RequestInvalida);

        RuleFor(r => r.Id)
            .NotEmpty()
            .WithErrorCatalog(ErrorCatalog.Cliente.IdInvalido);

        RuleFor(r => r.Nome)
            .NotEmpty()
            .MaximumLength(120)
            .WithErrorCatalog(ErrorCatalog.Cliente.NomeInvalido);

        RuleFor(r => r.Email)
            .NotEmpty()
            .MaximumLength(150)
            .WithErrorCatalog(ErrorCatalog.Cliente.EmailInvalido);
    }
}

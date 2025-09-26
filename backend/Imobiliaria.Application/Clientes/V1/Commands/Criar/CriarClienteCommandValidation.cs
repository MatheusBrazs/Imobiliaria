using FluentValidation;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Application.Base.Extension;

namespace Imobiliaria.Application.Clientes.V1.Commands.Criar;

public class CriarClienteCommandValidation : AbstractValidator<CriarClienteCommand>
{
    public CriarClienteCommandValidation()
    {
        RuleFor(r => r)
            .NotNull()
            .WithErrorCatalog(ErrorCatalog.Cliente.RequestInvalida);

        RuleFor(r => r.Nome)
            .NotEmpty()
            .MaximumLength(120)
            .WithErrorCatalog(ErrorCatalog.Cliente.NomeInvalido);

        RuleFor(r => r.Email)
            .NotEmpty()
            .MaximumLength(150)
            .WithErrorCatalog(ErrorCatalog.Cliente.EmailInvalido);

        RuleFor(r => r.Cpf)
            .NotEmpty()
            .MaximumLength(11)
            .WithErrorCatalog(ErrorCatalog.Cliente.CpfInvalido);
    }
}

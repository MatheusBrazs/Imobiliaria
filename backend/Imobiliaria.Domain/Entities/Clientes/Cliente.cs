using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;

namespace Imobiliaria.Domain.Entities.Clientes;

public class Cliente : EntityBase<Cliente>
{
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string Cpf { get; private set; }

    public ICollection<Reserva> Reservas { get; private set; } = new List<Reserva>();
    public ICollection<Venda> Vendas { get; private set; } = new List<Venda>();

    public Cliente(string nome, string email, string cpf)
    {
        Nome = nome;
        Email = email;
        Cpf = cpf;
    }

    public void AtualizarCliente(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }
}

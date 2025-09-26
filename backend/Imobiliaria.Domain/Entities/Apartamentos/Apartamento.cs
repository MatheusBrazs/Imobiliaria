using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;

namespace Imobiliaria.Domain.Entities.Apartamentos;

public class Apartamento : EntityBase<Apartamento>
{
    public int Numero { get; private set; }
    public string Bloco { get; private set; }
    public StatusApartamento Status { get; private set; } = StatusApartamento.Disponivel;

    public ICollection<Reserva> Reservas { get; private set; } = new List<Reserva>();
    public ICollection<Venda> Vendas { get; private set; } = new List<Venda>();

    public Apartamento(int numero, string bloco)
    {
        Numero = numero;
        Bloco = bloco;
    }

    public Apartamento(Guid id, int numero, string bloco, StatusApartamento status, DateTime timestamp)
        :this(numero, bloco)
    {
        Id = id;
        Status = status;
        Timestamp = timestamp;
    }

    public void AtulizarApartamento(int numero, string bloco) 
    {
        Numero = numero;
        Bloco = bloco;
    }

    public void ReservarApartamento()
    {
        Status = StatusApartamento.Reservado;
    }

    public void VenderApartamento()
    {
        Status = StatusApartamento.Vendido;
    }

    public void DisponibilizarApartamento()
    {
        Status = StatusApartamento.Disponivel;
    }
}

public enum StatusApartamento
{
    Disponivel = 1,
    Reservado,
    Vendido
}

using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;

namespace Imobiliaria.Domain.AggregatesModel.ValueAggreate
{
    public class Value : EntityBase<Value>
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public StatusApartamento Status { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

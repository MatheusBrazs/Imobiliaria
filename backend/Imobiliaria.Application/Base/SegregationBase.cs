using Imobiliaria.Domain.Base;
using MediatR;

namespace Imobiliaria.Application.Base;

public abstract class SegregationBase<TRequest> : Paginacao<Result>, IRequest<Result>
    where TRequest : SegregationBase<TRequest>
{
}

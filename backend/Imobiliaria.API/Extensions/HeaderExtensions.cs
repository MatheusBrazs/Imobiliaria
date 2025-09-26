using Imobiliaria.Domain.Base;
using System.Globalization;

namespace Imobiliaria.API.Extensions;

public static class HeaderExtensions
{
    public static void AddPaginationData<T>(this IHeaderDictionary input, Paginacao<T> paginate)
        where T : class
    {
        input.Add("x-page-size", paginate.TamanhoPagina.ToString(CultureInfo.InvariantCulture));
        input.Add("x-page-number", paginate.NumeroPagina.ToString(CultureInfo.InvariantCulture));
        input.Add("x-total-page", paginate.TotalPaginas.ToString(CultureInfo.InvariantCulture));
        input.Add("x-total-count", paginate.TotalItens.ToString(CultureInfo.InvariantCulture));
    }
}


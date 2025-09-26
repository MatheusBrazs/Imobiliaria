using Asp.Versioning;
using Imobiliaria.API.Base.Presenters;
using Imobiliaria.API.Extensions;
using Imobiliaria.Application.Vendas.V1.Commands.Criar;
using Imobiliaria.Application.Vendas.V1.Commands.Deletar;
using Imobiliaria.Application.Vendas.V1.Queries;
using Imobiliaria.Domain.Base;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Imobiliaria.API.Controllers.Vendas.V1;

[ApiConventionType(typeof(DefaultApiConventions))]
[ApiController]
[ProducesErrorResponseType(typeof(void))]
[Produces("application/json")]
[Consumes("application/json")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1")]
[Authorize]
public class VendasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Criar venda
    /// </summary>
    /// <returns></returns>
    /// <response code="201">Venda criada</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPost]
    [ProducesResponseType(typeof(CriarVendaCommandResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Criar([FromBody] VendaRequest request)
    {
        var result = await _mediator.Send(new CriarVendaCommand(request.ReservaId, request.Valor));
        return ApiResponseFactory.Cast(result, HttpStatusCode.Created);
    }

    /// <summary>
    /// Listar vendas
    /// </summary>
    /// <param name="cpf">Cpf do cliente</param>
    /// <param name="numeroPagina"> Número da página</param>
    /// <param name="tamanhoPagina"> Tamanho da página</param>
    /// <returns></returns>
    /// <response code="200">Lista vendas</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpGet]
    [ProducesResponseType(typeof(ListarVendasQueryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Listar([FromQuery] string cpf,
        [FromHeader(Name = "x-page-number")] int numeroPagina = 1,
        [FromHeader(Name = "x-page-size")] int tamanhoPagina = 10)
    {
        var queryRequest = new ListarVendasQuery(cpf)
            .WithPaginated(numeroPagina, tamanhoPagina);
        var result = await _mediator.Send(queryRequest);

        var dataPaginate = (Paginacao<ListarVendasQueryResponse>)result.Data;

        Response.Headers.AddPaginationData(dataPaginate);

        var response = ApiResponseFactory.Cast(dataPaginate.PaginacaoData, HttpStatusCode.OK);

        return response;
    }

    /// <summary>
    /// Deletar venda
    /// </summary>
    /// <param name="id">Identificador venda</param>
    /// <returns></returns>
    /// <response code="204">Venda deletada</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpDelete("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Deletar([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new DeletarVendaCommand(id));
        var response = ApiResponseFactory.Cast(result, HttpStatusCode.NoContent);

        return response;
    }
}

public record VendaRequest(Guid ReservaId, decimal Valor);
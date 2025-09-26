using Asp.Versioning;
using Imobiliaria.API.Base.Presenters;
using Imobiliaria.API.Extensions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;
using Imobiliaria.Application.Reservas.V1.Commands.Criar;
using Imobiliaria.Application.Reservas.V1.Commands.Deletar;
using Imobiliaria.Application.Reservas.V1.Queries;
using Imobiliaria.Domain.Base;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Imobiliaria.API.Controllers.Reservas.V1;

[ApiConventionType(typeof(DefaultApiConventions))]
[ApiController]
[ProducesErrorResponseType(typeof(void))]
[Produces("application/json")]
[Consumes("application/json")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1")]
[Authorize]
public class ReservasController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Criar reserva
    /// </summary>
    /// <returns></returns>
    /// <response code="201">Reserva criada</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPost]
    [ProducesResponseType(typeof(CriarReservaCommandResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Criar([FromBody] ReservaRequest request)
    {
        var result = await _mediator.Send(new CriarReservaCommand(request.ClienteId, request.ApartamentoId));
        return ApiResponseFactory.Cast(result, HttpStatusCode.Created);
    }

    /// <summary>
    /// Listar reservas
    /// </summary>
    /// <param name="cpf">Cpf do cliente</param>
    /// <param name="numeroPagina"> Número da página</param>
    /// <param name="tamanhoPagina"> Tamanho da página</param>
    /// <returns></returns>
    /// <response code="200">Lista reservas</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpGet]
    [ProducesResponseType(typeof(ListarReservasQueryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Listar([FromQuery] string cpf,
        [FromHeader(Name = "x-page-number")] int numeroPagina = 1,
        [FromHeader(Name = "x-page-size")] int tamanhoPagina = 10)
    {
        var queryRequest = new ListarReservasQuery(cpf)
            .WithPaginated(numeroPagina, tamanhoPagina);
        var result = await _mediator.Send(queryRequest);

        var dataPaginate = (Paginacao<ListarReservasQueryResponse>)result.Data;

        Response.Headers.AddPaginationData(dataPaginate);

        var response = ApiResponseFactory.Cast(dataPaginate.PaginacaoData, HttpStatusCode.OK);

        return response;
    }

    /// <summary>
    /// Deletar reserva
    /// </summary>
    /// <param name="id">Identificador reserva</param>
    /// <returns></returns>
    /// <response code="204">Reserva deletada</response>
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
        var result = await _mediator.Send(new DeletarReservaCommand(id));
        var response = ApiResponseFactory.Cast(result, HttpStatusCode.NoContent);

        return response;
    }
}

public record ReservaRequest(Guid ApartamentoId, Guid ClienteId);
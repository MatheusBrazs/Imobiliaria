using Asp.Versioning;
using Imobiliaria.API.Base.Presenters;
using Imobiliaria.API.Extensions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;
using Imobiliaria.Application.Apartamentos.V1.Commands.Criar;
using Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;
using Imobiliaria.Application.Apartamentos.V1.Queries;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Imobiliaria.API.Controllers.Apartamentos.V1;

[ApiConventionType(typeof(DefaultApiConventions))]
[ApiController]
[ProducesErrorResponseType(typeof(void))]
[Produces("application/json")]
[Consumes("application/json")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1")]
[Authorize]
public class ApartamentosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApartamentosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Criar apartamento
    /// </summary>
    /// <returns></returns>
    /// <response code="201">Apartamento criado</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPost]
    [ProducesResponseType(typeof(CriarApartamentoCommandResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Criar([FromBody] ApartamentoRequest request)
    {
        var result = await _mediator.Send(new CriarApartamentoCommand(request.Numero, request.Bloco));
        return ApiResponseFactory.Cast(result, HttpStatusCode.Created);
    }

    /// <summary>
    /// Listar apartamentos
    /// </summary>
    /// <param name="numero">Número do apartamento</param>
    /// <param name="bloco">Bloco do apartamento</param>
    /// <param name="status">Status do apartamento</param>
    /// <param name="numeroPagina"> Número da página</param>
    /// <param name="tamanhoPagina"> Tamanho da página</param>
    /// <returns></returns>
    /// <response code="200">Lista apartamentos</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpGet]
    [ProducesResponseType(typeof(ListarApartamentosQueryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Listar([FromQuery] int? numero,
        [FromQuery] string bloco,
        [FromQuery] StatusApartamento? status,
        [FromHeader(Name = "x-page-number")] int numeroPagina = 1,
        [FromHeader(Name = "x-page-size")] int tamanhoPagina = 10)
    {
        var queryRequest = new ListarApartamentosQuery(numero, bloco, status)
            .WithPaginated(numeroPagina, tamanhoPagina);
        var result = await _mediator.Send(queryRequest);

        var dataPaginate = (Paginacao<ListarApartamentosQueryResponse>)result.Data;

        Response.Headers.AddPaginationData(dataPaginate);

        var response = ApiResponseFactory.Cast(dataPaginate.PaginacaoData, HttpStatusCode.OK);

        return response;
    }

    /// <summary>
    /// Atualizar apartamento
    /// </summary>
    /// <param name="id">Identificador apartamento</param>
    /// <returns></returns>
    /// <response code="204">Apartamento atualizado</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPut("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> UpdateValueV1Async([FromRoute] Guid id, [FromBody] ApartamentoRequest request)
    {
        var result = await _mediator.Send(new AtualizarApartamentoCommand(id, request.Numero, request.Bloco));
        var response = ApiResponseFactory.Cast(result, HttpStatusCode.NoContent);

        return response;
    }

    /// <summary>
    /// Deletar apartamento
    /// </summary>
    /// <param name="id">Identificador apartamento</param>
    /// <returns></returns>
    /// <response code="204">Apartamento deletado</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpDelete("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> UpdateValueV1Async([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new DeletarApartamentoCommand(id));
        var response = ApiResponseFactory.Cast(result, HttpStatusCode.NoContent);

        return response;
    }
}

public record ApartamentoRequest(int Numero, string Bloco);


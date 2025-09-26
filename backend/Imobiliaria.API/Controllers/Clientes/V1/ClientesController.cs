using Asp.Versioning;
using Imobiliaria.API.Base.Presenters;
using Imobiliaria.API.Extensions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;
using Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;
using Imobiliaria.Application.Clientes.V1.Commands.Criar;
using Imobiliaria.Application.Clientes.V1.Queries;
using Imobiliaria.Domain.Base;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Imobiliaria.API.Controllers.Clientes.V1;

[ApiConventionType(typeof(DefaultApiConventions))]
[ApiController]
[ProducesErrorResponseType(typeof(void))]
[Produces("application/json")]
[Consumes("application/json")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Criar cliente
    /// </summary>
    /// <returns></returns>
    /// <response code="201">Cliente criado</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPost]
    [ProducesResponseType(typeof(CriarClienteCommandResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Criar([FromBody] CriarClienteRequest request)
    {
        var result = await _mediator.Send(new CriarClienteCommand(request.Nome, request.Email, request.Cpf));
        return ApiResponseFactory.Cast(result, HttpStatusCode.Created);
    }

    /// <summary>
    /// Listar clientes
    /// </summary>
    /// <param name="cpf">Cpf do cliente</param>
    /// <param name="email">Email do cliente</param>
    /// <param name="numeroPagina"> Número da página</param>
    /// <param name="tamanhoPagina"> Tamanha da página</param>
    /// <returns></returns>
    /// <response code="200">Lista de clientes</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpGet]
    [ProducesResponseType(typeof(ListarClientesQueryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Listar([FromQuery] string cpf,
        [FromQuery] string email,
        [FromHeader(Name = "x-page-number")] int numeroPagina = 1,
        [FromHeader(Name = "x-page-size")] int tamanhoPagina = 10)
    {
        var queryRequest = new ListarClientesQuery(cpf, email)
            .WithPaginated(numeroPagina, tamanhoPagina);
        var result = await _mediator.Send(queryRequest);

        var dataPaginate = (Paginacao<ListarClientesQueryResponse>)result.Data;

        Response.Headers.AddPaginationData(dataPaginate);

        var response = ApiResponseFactory.Cast(dataPaginate.PaginacaoData, HttpStatusCode.OK);

        return response;
    }

    /// <summary>
    /// Atualizar cliente
    /// </summary>
    /// <param name="id">Identificador cliente</param>
    /// <returns></returns>
    /// <response code="204">Cliente atualizado</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Não autorizado</response>
    /// <response code="500">Internal Server Errror</response>
    [HttpPut("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> UpdateValueV1Async([FromRoute] Guid id, [FromBody] AtualizarClienteRequest request)
    {
        var result = await _mediator.Send(new AtualizarClienteCommand(id, request.Nome, request.Email));
        var response = ApiResponseFactory.Cast(result, HttpStatusCode.NoContent);

        return response;
    }

    /// <summary>
    /// Deletar cliente
    /// </summary>
    /// <param name="id">Identificador cliente</param>
    /// <returns></returns>
    /// <response code="204">Cliente deletado</response>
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

public record CriarClienteRequest(string Nome, string Email, string Cpf);

public record AtualizarClienteRequest(string Nome, string Email);
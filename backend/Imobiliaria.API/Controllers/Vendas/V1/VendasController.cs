using Asp.Versioning;
using Imobiliaria.API.Base.Presenters;
using Imobiliaria.Application.Vendas.V1.Commands;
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
    /// <response code="500">Internal Server Errror</response>
    [HttpPost]
    [ProducesResponseType(typeof(CriarVendaCommandResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> Criar([FromBody] CriarVendaCommand command)
    {
        var result = await _mediator.Send(command);
        return ApiResponseFactory.Cast(result, HttpStatusCode.Created);
    }
}
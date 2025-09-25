using Imobiliaria.Application.Vendas.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VendasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("finalizar")]
    public async Task<IActionResult> Finalizar([FromBody] FinalizarVendaCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
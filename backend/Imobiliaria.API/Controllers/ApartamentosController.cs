using Imobiliaria.Application.Apartamentos.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApartamentosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApartamentosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarApartamentoCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var result = await _mediator.Send(new ListarApartamentosQuery());
        return Ok(result);
    }
}
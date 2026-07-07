using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Games.Commands.CreateGame;
using SportsCommunity.Application.Features.Games.Commands.DeleteGame;
using SportsCommunity.Application.Features.Games.Commands.UpdateGame;
using SportsCommunity.Application.Features.Games.Queries.GetGameById;
using SportsCommunity.Application.Features.Games.Queries.GetGames;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/games")]
public class GamesController : ControllerBase
{
    private readonly IMediator _mediator;

    public GamesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] GetGamesQuery query)
        => Ok(await _mediator.Send(query));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetGameByIdQuery(id)));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateGameCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGameRequest request)
        => Ok(await _mediator.Send(new UpdateGameCommand(
            id, request.Title, request.Description, request.Venue,
            request.GameDate, request.StartTime, request.EndTime,
            request.PricePerPlayer, request.TotalSlots, request.Status)));

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteGameCommand(id));
        return NoContent();
    }
}

public record UpdateGameRequest(
    string Title, string Description, string Venue,
    DateOnly GameDate, TimeOnly StartTime, TimeOnly EndTime,
    decimal PricePerPlayer, int TotalSlots, string Status);

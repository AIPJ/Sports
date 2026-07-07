using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Waitlist.Commands.JoinWaitlist;
using SportsCommunity.Application.Features.Waitlist.Commands.JoinBatchWaitlist;
using SportsCommunity.Application.Features.Waitlist.Queries.GetWaitlist;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/waitlist")]
[Authorize]
public class WaitlistController : ControllerBase
{
    private readonly IMediator _mediator;

    public WaitlistController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Join([FromBody] JoinWaitlistRequest request)
        => Ok(await _mediator.Send(new JoinWaitlistCommand(request.GameId)));

    [HttpPost("batch/{batchId:guid}")]
    public async Task<IActionResult> JoinBatch(Guid batchId)
        => Ok(await _mediator.Send(new JoinBatchWaitlistCommand(batchId)));

    [HttpGet("{gameId:guid}")]
    public async Task<IActionResult> GetByGame(Guid gameId)
        => Ok(await _mediator.Send(new GetWaitlistQuery(gameId)));
}

public record JoinWaitlistRequest(Guid GameId);

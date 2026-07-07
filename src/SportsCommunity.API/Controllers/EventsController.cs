using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Events.Queries.GetBatchBookingDetails;
using SportsCommunity.Application.Features.Events.Queries.GetPublishedEvents;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/events")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("published")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublished([FromQuery] GetPublishedEventsQuery query)
        => Ok(await _mediator.Send(query));

    [HttpGet("batches/{batchId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBatchDetails(Guid batchId)
        => Ok(await _mediator.Send(new GetBatchBookingDetailsQuery(batchId)));
}

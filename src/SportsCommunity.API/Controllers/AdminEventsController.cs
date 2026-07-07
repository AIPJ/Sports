using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Events.Commands.CancelEvent;
using SportsCommunity.Application.Features.Events.Commands.CreateEvent;
using SportsCommunity.Application.Features.Events.Commands.DuplicateEvent;
using SportsCommunity.Application.Features.Events.Commands.PublishEvent;
using SportsCommunity.Application.Features.Events.Commands.UpdateEvent;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Application.Features.Events.Queries.GetAdminEvents;
using SportsCommunity.Application.Features.Events.Queries.GetEventById;
using SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/events")]
[Authorize(Policy = "CommunityAdmin")]
public class AdminEventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminEventsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] GetAdminEventsQuery query)
        => Ok(await _mediator.Send(query));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventRequest request)
    {
        var result = await _mediator.Send(new CreateEventCommand(
            request.CommunityId, request.Title, request.Description, request.SportType,
            request.VenueName, request.VenueAddress, request.City, request.Latitude, request.Longitude,
            request.EventDate, request.Visibility, request.CancellationPolicy, request.BannerImageUrl,
            request.TimeSlots));
        return CreatedAtAction(nameof(GetById), new { id = result.Session.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetEventByIdQuery(id)));

    [HttpGet("{id:guid}/full-details")]
    public async Task<IActionResult> GetFullDetails(Guid id)
        => Ok(await _mediator.Send(new GetEventFullDetailsQuery(id)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEventRequest request)
        => Ok(await _mediator.Send(new UpdateEventCommand(
            id, request.Title, request.Description, request.SportType,
            request.VenueName, request.VenueAddress, request.City, request.Latitude, request.Longitude,
            request.EventDate, request.Visibility, request.CancellationPolicy, request.BannerImageUrl)));

    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id)
        => Ok(await _mediator.Send(new PublishEventCommand(id)));

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
        => Ok(await _mediator.Send(new CancelEventCommand(id)));

    [HttpPost("{id:guid}/duplicate")]
    public async Task<IActionResult> Duplicate(Guid id)
    {
        var result = await _mediator.Send(new DuplicateEventCommand(id));
        return CreatedAtAction(nameof(GetById), new { id = result.Session.Id }, result);
    }
}

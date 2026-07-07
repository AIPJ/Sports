using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Bookings.Commands.CancelBooking;
using SportsCommunity.Application.Features.Bookings.Commands.CreateBooking;
using SportsCommunity.Application.Features.Bookings.Commands.CreateBatchBooking;
using SportsCommunity.Application.Features.Bookings.Queries.GetMyBookings;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
        => Ok(await _mediator.Send(new CreateBookingCommand(request.GameId)));

    [HttpPost("batch/{batchId:guid}")]
    public async Task<IActionResult> CreateForBatch(Guid batchId)
        => Ok(await _mediator.Send(new CreateBatchBookingCommand(batchId)));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _mediator.Send(new CancelBookingCommand(id));
        return NoContent();
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        => Ok(await _mediator.Send(new GetMyBookingsQuery(pageNumber, pageSize)));
}

public record CreateBookingRequest(Guid GameId);

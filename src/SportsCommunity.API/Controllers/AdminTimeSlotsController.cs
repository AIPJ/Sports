using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Events.Commands.ManageBatches;
using SportsCommunity.Application.Features.Events.Commands.ManageTimeSlots;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[Authorize]
public class AdminTimeSlotsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminTimeSlotsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("events/{eventId:guid}/timeslots")]
    public async Task<IActionResult> Create(Guid eventId, [FromBody] CreateTimeSlotRequest request)
        => Ok(await _mediator.Send(new CreateTimeSlotCommand(
            eventId, request.StartTime, request.EndTime,
            request.CourtName, request.Notes, request.DisplayOrder)));

    [HttpPut("timeslots/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTimeSlotRequest request)
        => Ok(await _mediator.Send(new UpdateTimeSlotCommand(
            id, request.StartTime, request.EndTime,
            request.CourtName, request.Notes, request.DisplayOrder)));

    [HttpDelete("timeslots/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => Ok(await _mediator.Send(new DeleteTimeSlotCommand(id)));
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[Authorize]
public class AdminBatchesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminBatchesController(IMediator mediator) => _mediator = mediator;

    [HttpPost("timeslots/{timeSlotId:guid}/batches")]
    public async Task<IActionResult> Create(Guid timeSlotId, [FromBody] CreateBatchRequest request)
        => Ok(await _mediator.Send(new CreateBatchCommand(
            timeSlotId, request.BatchName, request.SkillLevel, request.MaxSlots, request.PricePerPlayer,
            request.GenderRestriction, request.AgeMin, request.AgeMax, request.WaitlistEnabled,
            request.WaitlistLimit, request.BookingOpenAt, request.BookingCloseAt,
            request.Notes, request.DisplayOrder)));

    [HttpPut("batches/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBatchRequest request)
        => Ok(await _mediator.Send(new UpdateBatchCommand(
            id, request.BatchName, request.SkillLevel, request.MaxSlots, request.PricePerPlayer,
            request.GenderRestriction, request.AgeMin, request.AgeMax, request.WaitlistEnabled,
            request.WaitlistLimit, request.BookingOpenAt, request.BookingCloseAt,
            request.Notes, request.DisplayOrder, request.Status)));

    [HttpDelete("batches/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => Ok(await _mediator.Send(new DeleteBatchCommand(id)));
}

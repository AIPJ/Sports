using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Bookings.Queries.GetAdminBookings;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/bookings")]
[Authorize(Policy = "CommunityAdmin")]
public class AdminBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminBookingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] GetAdminBookingsQuery query)
        => Ok(await _mediator.Send(query));
}

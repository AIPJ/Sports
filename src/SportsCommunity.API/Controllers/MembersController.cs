using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Members.Commands.UpdateMemberProfile;
using SportsCommunity.Application.Features.Members.DTOs;
using SportsCommunity.Application.Features.Members.Queries.GetMyMemberProfile;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/members")]
[Authorize]
public class MembersController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembersController(IMediator mediator) => _mediator = mediator;

    [HttpGet("me/profile")]
    public async Task<IActionResult> GetMyProfile()
        => Ok(await _mediator.Send(new GetMyMemberProfileQuery()));

    [HttpPut("me/profile")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMemberProfileRequest request)
        => Ok(await _mediator.Send(new UpdateMemberProfileCommand(
            request.DisplayName,
            request.DateOfBirth,
            request.AddressLine,
            request.State,
            request.Country,
            request.Pincode,
            request.FavoriteSports,
            request.PlayLevel,
            request.Gender,
            request.Email)));
}

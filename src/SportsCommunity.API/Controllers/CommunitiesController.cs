using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Communities.Commands.AssignCommunityAdmin;
using SportsCommunity.Application.Features.Communities.Commands.CreateCommunity;
using SportsCommunity.Application.Features.Communities.Commands.DeleteCommunity;
using SportsCommunity.Application.Features.Communities.Commands.JoinCommunity;
using SportsCommunity.Application.Features.Communities.Commands.LeaveCommunity;
using SportsCommunity.Application.Features.Communities.Commands.UpdateCommunity;
using SportsCommunity.Application.Features.Communities.DTOs;
using SportsCommunity.Application.Features.Communities.Queries.GetCommunities;
using SportsCommunity.Application.Features.Communities.Queries.GetCommunityById;
using SportsCommunity.Application.Features.Communities.Queries.GetCommunityMembers;
using SportsCommunity.Application.Features.Communities.Queries.GetCommunityPlatformDetail;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/communities")]
public class CommunitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CommunitiesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] GetCommunitiesQuery query)
        => Ok(await _mediator.Send(query));

    [HttpGet("{id:guid}/platform-detail")]
    [Authorize(Policy = "SuperAdmin")]
    public async Task<IActionResult> GetPlatformDetail(Guid id)
        => Ok(await _mediator.Send(new GetCommunityPlatformDetailQuery(id)));

    [HttpPost("{id:guid}/assign-admin")]
    [Authorize(Policy = "SuperAdmin")]
    public async Task<IActionResult> AssignAdmin(Guid id, [FromBody] AssignCommunityAdminRequest request)
        => Ok(await _mediator.Send(new AssignCommunityAdminCommand(
            id,
            request.AdminEmail,
            request.AdminPassword,
            request.AdminFirstName,
            request.AdminLastName,
            request.AdminPhoneNumber)));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetCommunityByIdQuery(id)));

    [HttpPost]
    [Authorize(Policy = "SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateCommunityCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Community.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCommunityRequest request)
        => Ok(await _mediator.Send(new UpdateCommunityCommand(
            id, request.Name, request.Description, request.LogoUrl,
            request.SportType, request.City, request.Address,
            request.Latitude, request.Longitude, request.Visibility)));

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteCommunityCommand(id));
        return NoContent();
    }

    [HttpPost("{id:guid}/join")]
    [Authorize]
    public async Task<IActionResult> Join(Guid id)
        => Ok(await _mediator.Send(new JoinCommunityCommand(id)));

    [HttpPost("{id:guid}/leave")]
    [Authorize]
    public async Task<IActionResult> Leave(Guid id)
    {
        await _mediator.Send(new LeaveCommunityCommand(id));
        return NoContent();
    }

    [HttpGet("{id:guid}/members")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMembers(Guid id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
        => Ok(await _mediator.Send(new GetCommunityMembersQuery(id, pageNumber, pageSize)));
}

public record UpdateCommunityRequest(
    string Name, string Description, string? LogoUrl, string SportType,
    string City, string Address, double? Latitude, double? Longitude, string Visibility);

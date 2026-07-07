using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsCommunity.Application.Features.Admin.Commands.UpdateAdminProfile;
using SportsCommunity.Application.Features.Admin.Commands.UploadKycDocument;
using SportsCommunity.Application.Features.Admin.DTOs;
using SportsCommunity.Application.Features.Admin.Queries.GetMyAdminCommunity;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[Authorize(Policy = "CommunityAdmin")]
public class AdminCommunityController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminCommunityController(IMediator mediator) => _mediator = mediator;

    [HttpGet("my-community")]
    public async Task<IActionResult> GetMyCommunity()
        => Ok(await _mediator.Send(new GetMyAdminCommunityQuery()));

    [HttpPut("my-community/profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateAdminProfileRequest request)
        => Ok(await _mediator.Send(new UpdateAdminProfileCommand(
            request.DisplayName, request.Address, request.InstagramUrl,
            request.FacebookUrl, request.PhoneNumber, request.ContactEmail)));

    [HttpPost("my-community/upload-kyc")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadKyc([FromForm] string documentType, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest("File is required.");

        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadKycDocumentCommand(
            documentType, stream, file.FileName));
        return Ok(result);
    }
}

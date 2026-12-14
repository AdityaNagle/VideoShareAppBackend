using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoShare.Api.DTOs;
using VideoShare.Api.Services;

namespace VideoShare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadsController : ControllerBase
{
    private readonly ICloudinarySignatureService _cloudinaryService;

    public UploadsController(ICloudinarySignatureService cloudinaryService)
    {
        _cloudinaryService = cloudinaryService;
    }

    [Authorize]
    [HttpPost("signature")]
    public ActionResult<UploadSignatureResponse> CreateSignature([FromBody] UploadSignatureRequest? request)
    {
        if (!_cloudinaryService.IsConfigured())
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Cloudinary credentials are not configured. Set Cloudinary:CloudName, Cloudinary:ApiKey, and Cloudinary:ApiSecret in appsettings or environment variables."
            });
        }

        var response = _cloudinaryService.CreateSignedUploadParams(request?.Folder, request?.PublicId);
        return Ok(response);
    }
}

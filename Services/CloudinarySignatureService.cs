using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using VideoShare.Api.DTOs;
using VideoShare.Api.Options;

namespace VideoShare.Api.Services;

public interface ICloudinarySignatureService
{
    bool IsConfigured();
    UploadSignatureResponse CreateSignedUploadParams(string? folder, string? publicId);
}

public class CloudinarySignatureService : ICloudinarySignatureService
{
    private readonly CloudinaryOptions _options;

    public CloudinarySignatureService(IOptions<CloudinaryOptions> options)
    {
        _options = options.Value;
    }

    public bool IsConfigured() =>
        !string.IsNullOrWhiteSpace(_options.CloudName) &&
        !string.IsNullOrWhiteSpace(_options.ApiKey) &&
        !string.IsNullOrWhiteSpace(_options.ApiSecret) &&
        !_options.CloudName.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase);

    public UploadSignatureResponse CreateSignedUploadParams(string? folder, string? publicId)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var effectiveFolder = string.IsNullOrWhiteSpace(folder)
            ? _options.DefaultFolder
            : folder.Trim();

        var parametersToSign = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["folder"] = effectiveFolder,
            ["timestamp"] = timestamp.ToString()
        };

        string? normalizedPublicId = null;
        if (!string.IsNullOrWhiteSpace(publicId))
        {
            normalizedPublicId = publicId.Trim();
            parametersToSign["public_id"] = normalizedPublicId;
        }

        var queryString = string.Join("&", parametersToSign.Select(kvp => $"{kvp.Key}={kvp.Value}"));
        var stringToSign = $"{queryString}{_options.ApiSecret}";
        var signature = ComputeSha1Hex(stringToSign);

        return new UploadSignatureResponse(
            Signature: signature,
            Timestamp: timestamp,
            ApiKey: _options.ApiKey,
            CloudName: _options.CloudName,
            Folder: effectiveFolder,
            PublicId: normalizedPublicId,
            UploadUrl: $"https://api.cloudinary.com/v1_1/{_options.CloudName}/video/upload"
        );
    }

    internal static string ComputeSha1Hex(string input)
    {
        var hashBytes = SHA1.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}

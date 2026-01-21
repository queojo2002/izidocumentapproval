using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using IZI.DA.Application.Interface.Interface.IServices;
using Microsoft.Extensions.Configuration;

namespace IZI.DA.Application.Implement.Services;

public class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration config)
    {
        var acc = new Account(
            config["Cloudinary:Cloud"],
            config["Cloudinary:ApiKey"],
            config["Cloudinary:ApiSecret"]
        );

        _cloudinary = new Cloudinary(acc);
    }

    public async Task<RawUploadResult> UploadExcelAsync(Stream stream, string fileName, string folder)
    {
        stream.Position = 0;

        var uploadParams = new RawUploadParams
        {
            File = new FileDescription(fileName, stream),
            Folder = folder,
            PublicId = Path.GetFileNameWithoutExtension(fileName),
            Overwrite = true
        };

        return await _cloudinary.UploadAsync(uploadParams);
    }
}


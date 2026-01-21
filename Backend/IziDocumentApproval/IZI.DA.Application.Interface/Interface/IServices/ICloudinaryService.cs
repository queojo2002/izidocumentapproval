using CloudinaryDotNet.Actions;

namespace IZI.DA.Application.Interface.Interface.IServices;

public interface ICloudinaryService
{
    public Task<RawUploadResult> UploadExcelAsync(Stream stream, string fileName, string folder);
}


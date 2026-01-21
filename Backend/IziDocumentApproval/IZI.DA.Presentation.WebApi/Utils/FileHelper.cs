using System.IO.Compression;

namespace IZI.DA.Presentation.WebApi.Utils
{
    public class FileHelper
    {
        public static async Task<(string savedFileName, string originalFileName)> SaveSingleFileAsync(IFormFile file, string saveDirectory)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));

            string originalFileName = file.FileName;
            string savedFileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            string savedFilePath = Path.Combine(saveDirectory, savedFileName);

            Directory.CreateDirectory(saveDirectory); // Đảm bảo thư mục tồn tại

            using (var stream = new FileStream(savedFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (savedFileName, originalFileName);
        }

        public static async Task<(string savedZipName, string originalZipName)> SaveFilesAsZipAsync(IFormFileCollection files, string saveDirectory)
        {
            if (files == null || files.Count == 0) throw new ArgumentException("No files provided.");

            string originalZipName = "Files_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + ".zip";
            string savedZipName = $"{Guid.NewGuid()}.zip";
            string zipFilePath = Path.Combine(saveDirectory, savedZipName);

            Directory.CreateDirectory(saveDirectory); // Đảm bảo thư mục tồn tại

            using (var zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
            {
                foreach (var file in files)
                {
                    string fileName = file.FileName;
                    var zipEntry = zipArchive.CreateEntry(fileName, CompressionLevel.Optimal);

                    using (var entryStream = zipEntry.Open())
                    using (var fileStream = file.OpenReadStream())
                    {
                        await fileStream.CopyToAsync(entryStream);
                    }
                }
            }

            return (savedZipName, originalZipName);
        }
    }
}

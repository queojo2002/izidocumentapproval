interface NormalizedFile {
  name: string;
  url: string;
  asset_id: string | null;
}

export function normalizeUploadedFiles(fileList: any[]): NormalizedFile[] {
  if (!Array.isArray(fileList)) return [];

  return fileList
    .map((file) => {
      // Trường hợp file vừa upload lên Cloudinary
      if (file.originFileObj instanceof File && file.response) {
        const { name } = file.originFileObj;
        const { secure_url, asset_id } = file.response;

        return {
          name: name,
          url: secure_url,
          asset_id: asset_id?.toString() ?? null
        };
      }

      // Trường hợp file đã có sẵn (từ DB)
      if (file.url) {
        return {
          name: file.name,
          url: file.url,
          asset_id: file.asset_id?.toString() ?? null
        };
      }

      // Bỏ qua file không hợp lệ
      return null;
    })
    .filter(Boolean) as NormalizedFile[];
}

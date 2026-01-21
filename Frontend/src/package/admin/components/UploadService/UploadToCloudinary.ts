export const uploadToCloudinary = (options: any) => {
  const { file, onProgress, onSuccess, onError } = options;

  const formData = new FormData();
  formData.append("file", file);
  formData.append("upload_preset", "dpdtechtest");

  const isDoc = file.type.includes("pdf");
  const endpoint = isDoc
    ? "https://api.cloudinary.com/v1_1/dbbzsak8k/raw/upload"
    : "https://api.cloudinary.com/v1_1/dbbzsak8k/auto/upload";

  const xhr = new XMLHttpRequest();

  xhr.open("POST", endpoint);

  xhr.upload.onprogress = (event) => {
    if (event.lengthComputable) {
      const percent = Math.round((event.loaded / event.total) * 100);
      file.status = "uploading"; // bắt buộc
      file.percent = percent; // bắt buộc
      onProgress({ percent, file });
    }
  };

  xhr.onload = () => {
    if (xhr.status === 200) {
      const data = JSON.parse(xhr.responseText);
      onSuccess(data, file);
    } else {
      if (xhr.responseText.includes("File size too large")) {
        onError(new Error("File size exceeds the maximum allowed"));
      } else {
        onError(new Error("Upload failed"));
      }
    }
  };

  xhr.onerror = () => {
    onError(new Error("Upload error"));
  };

  xhr.send(formData);
};

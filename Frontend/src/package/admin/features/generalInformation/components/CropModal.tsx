import { Modal, Slider } from "antd";
import { useState } from "react";
import Cropper from "react-easy-crop";

interface Props {
  open: boolean;
  image: string;
  onCancel: () => void;
  onOk: (file: File) => void;
}
// cropImage.ts
export const getCroppedImg = async (imageSrc: string, crop: any): Promise<File> => {
  const image = new Image();
  image.src = imageSrc;
  await new Promise((resolve) => (image.onload = resolve));

  const canvas = document.createElement("canvas");
  const ctx = canvas.getContext("2d")!;

  canvas.width = crop.width;
  canvas.height = crop.height;

  ctx.drawImage(image, crop.x, crop.y, crop.width, crop.height, 0, 0, crop.width, crop.height);

  return new Promise((resolve) => {
    canvas.toBlob((blob) => {
      resolve(new File([blob!], "cropped.png", { type: "image/png" }));
    }, "image/png");
  });
};

export const CropModal = ({ open, image, onCancel, onOk }: Props) => {
  const [crop, setCrop] = useState({ x: 0, y: 0 });
  const [zoom, setZoom] = useState(1);
  const [croppedPixels, setCroppedPixels] = useState<any>(null);

  return (
    <Modal
      open={open}
      onCancel={onCancel}
      onOk={async () => {
        const file = await getCroppedImg(image, croppedPixels);
        onOk(file);
      }}
      title="Cắt ảnh"
      width={600}
    >
      <div style={{ position: "relative", width: "100%", height: 400 }}>
        <Cropper
          image={image}
          crop={crop}
          zoom={zoom}
          onCropChange={setCrop}
          onZoomChange={setZoom}
          onCropComplete={(_, pixels) => setCroppedPixels(pixels)}
        />
      </div>

      <Slider min={1} max={3} step={0.1} value={zoom} onChange={setZoom} />
    </Modal>
  );
};

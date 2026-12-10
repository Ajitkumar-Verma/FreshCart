import { profilePicturePolicy } from "../constants/profilePicture";

export const clampCropPosition = (value) => Math.max(0, Math.min(1, value));

export function squareCrop(width, height, zoom, position) {
  if (
    !Number.isFinite(width) ||
    !Number.isFinite(height) ||
    width <= 0 ||
    height <= 0
  )
    throw new Error("This picture has invalid dimensions.");
  const scale = Math.max(
    1,
    Math.min(profilePicturePolicy.maximumZoom, Number(zoom) || 1),
  );
  const side = Math.min(width, height) / scale;
  return {
    x: (width - side) * clampCropPosition(position.x),
    y: (height - side) * clampCropPosition(position.y),
    width: side,
    height: side,
  };
}

export function drawSquareCrop(canvas, image, crop) {
  const context = canvas.getContext("2d");
  if (!context)
    throw new Error("Photo editing is not available in this browser.");
  context.fillStyle = "#ffffff";
  context.fillRect(0, 0, canvas.width, canvas.height);
  context.drawImage(
    image,
    crop.x,
    crop.y,
    crop.width,
    crop.height,
    0,
    0,
    canvas.width,
    canvas.height,
  );
}

export async function croppedProfileFile(canvas) {
  const blob = await new Promise((resolve) =>
    canvas.toBlob(resolve, "image/jpeg", profilePicturePolicy.jpegQuality),
  );
  if (
    !blob ||
    !blob.size ||
    blob.size > profilePicturePolicy.uploadMaximumBytes
  )
    throw new Error(
      "The cropped photo could not be prepared. Try another picture.",
    );
  return new File([blob], "profile-photo.jpg", {
    type: "image/jpeg",
    lastModified: Date.now(),
  });
}

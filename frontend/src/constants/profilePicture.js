export const profilePicturePolicy = {
  sourceMaximumBytes: 10 * 1024 * 1024,
  uploadMaximumBytes: 2 * 1024 * 1024,
  outputSize: 512,
  maximumPixels: 40 * 1024 * 1024,
  maximumZoom: 4,
  jpegQuality: 0.9,
  acceptedTypes: ["image/jpeg", "image/png"],
};

import { translate } from "../translations";

// Files travel inside JSON as { fileName, contentType, size, contentBase64 } in both directions.

/** Decodes a Base64 string into bytes. */
export function base64ToBytes(base64) {
  const binary = atob(base64 || "");
  const bytes = new Uint8Array(binary.length);
  for (let index = 0; index < binary.length; index += 1) bytes[index] = binary.charCodeAt(index);
  return bytes;
}

/** Turns an API file ({ contentBase64, contentType }) into a Blob. */
export function fileToBlob(file) {
  return new Blob([base64ToBytes(file?.contentBase64)], { type: file?.contentType || "application/octet-stream" });
}

/** Creates an object URL for showing or opening an API file; call URL.revokeObjectURL when finished. */
export function fileObjectUrl(file) {
  return URL.createObjectURL(fileToBlob(file));
}

/** Saves an API file to the user's device with its own file name. */
export function saveFile(file, fallbackName = "download") {
  const url = fileObjectUrl(file);
  const link = document.createElement("a");
  link.href = url;
  link.download = file?.fileName || fallbackName;
  document.body.appendChild(link);
  link.click();
  link.remove();
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

/** Reads a browser File (or Blob with a name) into the upload shape the API expects. */
export function fileToUpload(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onerror = () => reject(reader.error || new Error(translate("error.fileRead")));
    reader.onload = () => {
      const result = String(reader.result || "");
      resolve({
        fileName: file.name || "upload",
        contentType: file.type || "application/octet-stream",
        contentBase64: result.slice(result.indexOf(",") + 1)
      });
    };
    reader.readAsDataURL(file);
  });
}

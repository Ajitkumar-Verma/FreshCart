import { httpClient } from "./httpClient";
import { apiRoutes } from "../config/api";
import { fileToUpload } from "../utils/fileContent";

const picturePath = apiRoutes.profile + "/picture";
export const profileApi = {
  picture: () => httpClient.get(picturePath, { suppressErrorToast: true }),
  uploadPicture: async (file) => httpClient.post(picturePath, await fileToUpload(file)),
  removePicture: () => httpClient.delete(picturePath),
};

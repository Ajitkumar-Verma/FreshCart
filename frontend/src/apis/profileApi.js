import { httpClient } from "./httpClient";
import { apiRoutes } from "../constants/api";

const picturePath = apiRoutes.profile + "/picture";
export const profileApi = {
  picture: () => httpClient.getAttachment(picturePath),
  uploadPicture: (file) => {
    const body = new FormData();
    body.append("file", file);
    return httpClient.postForm(picturePath, body);
  },
  removePicture: () => httpClient.delete(picturePath),
};

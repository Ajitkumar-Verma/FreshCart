import { httpClient } from "./httpClient";
import { fileToUpload } from "../utils/fileContent";
const options = { suppressErrorToast: true };
export const qualityApi = {
  order: (orderId) => httpClient.get(`/api/orders/${orderId}`, options),
  create: (orderId, body) =>
    httpClient.post(`/api/orders/${orderId}/support`, body, options),
  attach: async (caseId, messageId, file) =>
    httpClient.post(
      `/api/support/${caseId}/messages/${messageId}/attachments`,
      await fileToUpload(file),
      options,
    ),
  resolve: (caseId, body) =>
    httpClient.put(`/api/support/${caseId}/quality-resolution`, body, options),
};

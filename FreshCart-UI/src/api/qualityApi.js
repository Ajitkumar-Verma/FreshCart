import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
export const qualityApi = {
  order: (orderId) => httpClient.get(`/api/orders/${orderId}`, options),
  create: (orderId, body) =>
    httpClient.post(`/api/orders/${orderId}/support`, body, options),
  attach: (caseId, messageId, file) => {
    const form = new FormData();
    form.append("file", file);
    return httpClient.postForm(
      `/api/support/${caseId}/messages/${messageId}/attachments`,
      form,
      options,
    );
  },
  resolve: (caseId, body) =>
    httpClient.put(`/api/support/${caseId}/quality-resolution`, body, options),
};

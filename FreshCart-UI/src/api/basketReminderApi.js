import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
export const basketReminderApi = {
  set: (id, body) =>
    httpClient.put(`/api/wishlists/${id}/reminder`, body, options),
  complete: (id, reminderOn) =>
    httpClient.post(
      `/api/wishlists/${id}/reminder/complete`,
      { reminderOn },
      options,
    ),
};

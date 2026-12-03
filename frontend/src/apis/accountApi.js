import { httpClient } from "./httpClient";

export const accountApi = {
  forgotPassword: (email) => httpClient.post("/api/auth/forgot-password", { email }, { anonymous: true }),
  resetPassword: (body) => httpClient.post("/api/auth/reset-password", body, { anonymous: true }),
  changePassword: (body) => httpClient.post("/api/auth/change-password", body),
};

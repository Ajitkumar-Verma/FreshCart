import { httpClient } from "./httpClient";

export const accountApi = {
  verification: () => httpClient.get("/api/account/email-verification"),
  sendVerification: () =>
    httpClient.post("/api/account/email-verification/send", {}),
  verifyEmail: (body) =>
    httpClient.post("/api/auth/verify-email", body, { anonymous: true, suppressErrorToast: true }),
  sessions: () => httpClient.get("/api/account/sessions"),
  revokeSession: (id) =>
    httpClient.delete("/api/account/sessions/" + encodeURIComponent(id)),
  revokeOtherSessions: () => httpClient.delete("/api/account/sessions/others"),
  forgotPassword: (email) =>
    httpClient.post(
      "/api/auth/forgot-password",
      { email },
      { anonymous: true, suppressErrorToast: true },
    ),
  resetPassword: (body) =>
    httpClient.post("/api/auth/reset-password", body, { anonymous: true, suppressErrorToast: true }),
  changePassword: (body) => httpClient.post("/api/auth/change-password", body),
};

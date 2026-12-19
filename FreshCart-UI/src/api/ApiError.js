export class ApiError extends Error {
  constructor(message, status, code, traceId, fieldErrors = {}) {
    super(message);
    this.status = status;
    this.code = code;
    this.traceId = traceId;
    this.fieldErrors = fieldErrors;
  }
}

export const emptyApiResponse = (data = null) => ({
  status: 200,
  success: true,
  code: null,
  message: "Request completed",
  data,
  traceId: null,
  path: null,
});

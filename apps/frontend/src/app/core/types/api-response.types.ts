export type ApiResponse<T> = {
  ok: boolean;
  data: T;
};

export type ApiErrorResponse = {
  error?: {
    detail?: string; // ProblemDetails
    status?: number;
    title?: string;
    internalCode?: number;
    message?: string;
  };
  Message?: string; // Response record
};


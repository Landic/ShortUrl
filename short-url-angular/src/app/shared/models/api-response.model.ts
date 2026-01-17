export interface ApiError {
  message: string;
  statusCode?: number;
}

export interface OperationResult {
  success: boolean;
  message?: string;
  data?: any;
}
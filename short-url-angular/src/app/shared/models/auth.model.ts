export interface LoginRequest {
  name: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  password: string;
}

export interface AuthResult {
  token: string;
  name: string;
  role: string;
}

export interface User {
  name: string;
  role: string;
  token: string;
}
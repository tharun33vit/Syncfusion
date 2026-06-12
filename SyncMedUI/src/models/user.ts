export interface SignupRequest {
  username: string;
  email: string;
  password: string;
  dob: string;
}

export interface User {
  userId: number;
  name: string;
  email: string;
  username: string;
  balance: number;
  role: string;
}

// In development, requests go through the CRA proxy (see "proxy" in package.json)
// to http://localhost:5190, which avoids CORS. Set REACT_APP_API_BASE_URL to call
// the API directly (e.g. in production builds).
const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || '';

export interface User {
  id: string;
  firstName: string;
  lastName: string;
  emailId: string;
  role: number;
  roleDescription: string;
  status: number;
  statusDescription: string;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresAt: string;
  user: User;
}

interface ErrorBody {
  errors?: Record<string, string[]>;
  Detail?: string;
  detail?: string;
}

export async function login(emailId: string, password: string): Promise<LoginResponse> {
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}/api/v1/user/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ emailId, password }),
    });
  } catch {
    throw new Error('Unable to reach the server. Please try again later.');
  }

  const body = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(extractErrorMessage(response.status, body));
  }

  return body as LoginResponse;
}

function extractErrorMessage(status: number, body: ErrorBody | null): string {
  // Model validation errors (ValidationProblemDetails)
  if (body?.errors) {
    const messages = Object.values(body.errors).flat();
    if (messages.length) return messages.join(' ');
  }
  // GlobalExceptionMiddleware serialises PascalCase; ProblemDetails is camelCase
  const detail = body?.Detail ?? body?.detail;
  if (detail) return detail;
  if (status === 401) return 'Invalid email or password.';
  return 'Login failed. Please try again.';
}

import { fireEvent, render, screen } from '@testing-library/react';
import App from './App';

afterEach(() => {
  jest.restoreAllMocks();
  sessionStorage.clear();
});

test('shows the login screen first', () => {
  render(<App />);
  expect(screen.getByRole('button', { name: /sign in/i })).toBeInTheDocument();
});

function fillAndSubmit() {
  fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'user@example.com' } });
  fireEvent.change(screen.getByLabelText(/password/i), { target: { value: 'password123' } });
  fireEvent.click(screen.getByRole('button', { name: /sign in/i }));
}

test('shows the server error on unsuccessful login', async () => {
  jest.spyOn(global, 'fetch').mockResolvedValue(
    new Response(JSON.stringify({ Status: 401, Detail: 'Invalid email or password.' }), { status: 401 })
  );
  render(<App />);
  fillAndSubmit();
  expect(await screen.findByRole('alert')).toHaveTextContent('Invalid email or password.');
});

test('redirects to the dashboard on successful login', async () => {
  jest.spyOn(global, 'fetch').mockResolvedValue(
    new Response(
      JSON.stringify({
        accessToken: 'token',
        tokenType: 'Bearer',
        expiresAt: new Date(Date.now() + 3600_000).toISOString(),
        user: { firstName: 'Ada', lastName: 'Lovelace', roleDescription: 'Admin' },
      }),
      { status: 200 }
    )
  );
  render(<App />);
  fillAndSubmit();
  expect(await screen.findByRole('heading', { name: /dashboard/i })).toBeInTheDocument();
  expect(global.fetch).toHaveBeenCalledWith('/api/v1/user/login', expect.objectContaining({ method: 'POST' }));
});

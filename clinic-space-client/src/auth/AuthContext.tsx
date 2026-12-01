import { createContext, ReactNode, useContext, useState } from 'react';
import { LoginResponse, User } from '../api/authApi';

const STORAGE_KEY = 'clinicSpaceAuth';

interface AuthContextValue {
  session: LoginResponse | null;
  user: User | undefined;
  signIn: (loginResponse: LoginResponse) => void;
  signOut: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function loadSession(): LoginResponse | null {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    const session: LoginResponse | null = raw ? JSON.parse(raw) : null;
    if (session && new Date(session.expiresAt) > new Date()) return session;
  } catch {
    // ignore malformed storage
  }
  sessionStorage.removeItem(STORAGE_KEY);
  return null;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<LoginResponse | null>(loadSession);

  const signIn = (loginResponse: LoginResponse) => {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(loginResponse));
    setSession(loginResponse);
  };

  const signOut = () => {
    sessionStorage.removeItem(STORAGE_KEY);
    setSession(null);
  };

  return (
    <AuthContext.Provider value={{ session, user: session?.user, signIn, signOut }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within an AuthProvider');
  return ctx;
}

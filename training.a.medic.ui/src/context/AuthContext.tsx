import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import { apiRequest, getApiBase } from '../api/http';
import {
  getEmailFromAccessToken,
  getRolesFromAccessToken,
  getUserIdFromAccessToken,
} from '../auth/jwt';
import { authTokenStore } from '../auth/tokenStore';

type AuthUser = {
  userId: string;
  email: string;
  roles: string[];
};

type AuthContextValue = {
  user: AuthUser | null;
  accessToken: string | null;
  bootstrapping: boolean;
  login: (email: string, password: string) => Promise<{ ok: true } | { ok: false; message: string }>;
  logout: () => Promise<void>;
};

const AuthContext = createContext<AuthContextValue | null>(null);

function deriveUser(token: string | null): AuthUser | null {
  if (!token) return null;
  const userId = getUserIdFromAccessToken(token);
  const email = getEmailFromAccessToken(token) ?? '';
  const roles = getRolesFromAccessToken(token);
  if (!userId) return null;
  return { userId, email, roles };
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [accessToken, setAccessTokenState] = useState<string | null>(() => authTokenStore.get());
  const [bootstrapping, setBootstrapping] = useState(true);

  const setAccessToken = useCallback((token: string | null) => {
    authTokenStore.set(token);
    setAccessTokenState(token);
  }, []);

  useEffect(() => {
    const ac = new AbortController();
    (async () => {
      if (authTokenStore.get()) {
        setBootstrapping(false);
        return;
      }
      const base = getApiBase();
      try {
        const res = await fetch(`${base}/auth/refresh`, {
          method: 'POST',
          credentials: 'include',
          signal: ac.signal,
        });
        if (ac.signal.aborted) return;
        if (res.ok) {
          const data = (await res.json()) as { accessToken: string };
          setAccessToken(data.accessToken);
        }
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return;
      } finally {
        if (!ac.signal.aborted) setBootstrapping(false);
      }
    })();
    return () => ac.abort();
  }, [setAccessToken]);

  const login = useCallback(
    async (email: string, password: string) => {
      const base = getApiBase();
      const res = await fetch(`${base}/auth/login`, {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password }),
      });
      if (!res.ok) {
        let message = 'Login failed.';
        try {
          const body = (await res.json()) as { message?: string };
          if (body.message) message = body.message;
        } catch {
          /* ignore */
        }
        return { ok: false as const, message };
      }
      const data = (await res.json()) as {
        accessToken: string;
        userId: string;
        email: string;
        roles: string[];
      };
      setAccessToken(data.accessToken);
      return { ok: true as const };
    },
    [setAccessToken],
  );

  const logout = useCallback(async () => {
    await apiRequest('/auth/logout', { method: 'POST' });
    setAccessToken(null);
  }, [setAccessToken]);

  const user = useMemo(() => deriveUser(accessToken), [accessToken]);

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      accessToken,
      bootstrapping,
      login,
      logout,
    }),
    [user, accessToken, bootstrapping, login, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}

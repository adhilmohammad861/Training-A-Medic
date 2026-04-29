import { authTokenStore } from '../auth/tokenStore';

const apiBase = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5037';

let refreshInFlight: Promise<boolean> | null = null;

async function tryRefresh(): Promise<boolean> {
  refreshInFlight ??= (async () => {
    try {
      const res = await fetch(`${apiBase}/auth/refresh`, {
        method: 'POST',
        credentials: 'include',
      });
      if (!res.ok) return false;
      const data = (await res.json()) as { accessToken: string };
      authTokenStore.set(data.accessToken);
      return true;
    } catch {
      return false;
    } finally {
      refreshInFlight = null;
    }
  })();
  return refreshInFlight;
}

export function getApiBase(): string {
  return apiBase;
}

export async function apiRequest(path: string, init: RequestInit = {}): Promise<Response> {
  const headers = new Headers(init.headers);
  const token = authTokenStore.get();
  if (token) headers.set('Authorization', `Bearer ${token}`);

  const doFetch = () =>
    fetch(`${apiBase}${path}`, {
      ...init,
      headers,
      credentials: 'include',
    });

  let res = await doFetch();
  if (res.status === 401 && !path.startsWith('/auth/')) {
    const refreshed = await tryRefresh();
    if (refreshed) {
      const h = new Headers(init.headers);
      const t = authTokenStore.get();
      if (t) h.set('Authorization', `Bearer ${t}`);
      res = await fetch(`${apiBase}${path}`, {
        ...init,
        headers: h,
        credentials: 'include',
      });
    }
  }
  return res;
}

const roleClaimType =
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function decodePayload(token: string): Record<string, unknown> | null {
  try {
    const parts = token.split('.');
    if (parts.length < 2) return null;
    const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');
    const json = atob(padded);
    return JSON.parse(json) as Record<string, unknown>;
  } catch {
    return null;
  }
}

export function getRolesFromAccessToken(token: string): string[] {
  const payload = decodePayload(token);
  if (!payload) return [];
  const raw = payload[roleClaimType];
  if (Array.isArray(raw)) return raw.map(String);
  if (typeof raw === 'string') return [raw];
  return [];
}

export function getUserIdFromAccessToken(token: string): string | null {
  const payload = decodePayload(token);
  if (!payload) return null;
  const sub = payload.sub;
  return typeof sub === 'string' ? sub : null;
}

export function getEmailFromAccessToken(token: string): string | null {
  const payload = decodePayload(token);
  if (!payload) return null;
  const email = payload.email;
  return typeof email === 'string' ? email : null;
}

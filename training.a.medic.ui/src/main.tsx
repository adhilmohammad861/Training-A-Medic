import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { authTokenStore } from './auth/tokenStore';
import './index.css';
import App from './App.tsx';

// MOCK AUTH — inject fake Admin token for local SCORE-002 testing
// Remove this when AUTH-002 real login is ready
const mockPayload = {
  sub: 'aaaaaaaa-0000-0000-0000-000000000001',
  email: 'admin@test.com',
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': 'Admin',
  exp: 9999999999
};

const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
const payload = btoa(JSON.stringify(mockPayload));
const mockToken = `${header}.${payload}.mock-signature`;

authTokenStore.set(mockToken);

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <AuthProvider>
        <App />
      </AuthProvider>
    </BrowserRouter>
  </StrictMode>,
);
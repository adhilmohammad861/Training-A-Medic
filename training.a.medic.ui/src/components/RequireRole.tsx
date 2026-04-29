import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function RequireRole({
  role,
  children,
}: {
  role: string | string[];
  children: React.ReactNode;
}) {
  const { user } = useAuth();
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  const hasRole = Array.isArray(role)
    ? role.some((r) => user.roles.map((ur) => ur.toLowerCase()).includes(r.toLowerCase()))
    : user.roles.map((r) => r.toLowerCase()).includes(role.toLowerCase());
  if (!hasRole) {
    return <Navigate to="/" replace />;
  }
  return <>{children}</>;
}

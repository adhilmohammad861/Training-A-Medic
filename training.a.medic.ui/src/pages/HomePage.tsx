import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function HomePage() {
  const { user } = useAuth();

  const isAdmin = user?.roles.some((r) => r.toLowerCase() === 'admin');
  const isSuperAdmin = user?.roles.some((r) => r.toLowerCase() === 'superadmin');

  // Redirect to the appropriate home for the user's role
  if (isAdmin || isSuperAdmin) return <Navigate to="/admin" replace />;

  // Students and other roles land on the exam list
  return <Navigate to="/exam" replace />;
}

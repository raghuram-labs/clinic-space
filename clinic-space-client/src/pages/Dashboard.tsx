import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import './Dashboard.css';

export default function Dashboard() {
  const { user, signOut } = useAuth();
  const navigate = useNavigate();

  const handleSignOut = () => {
    signOut();
    navigate('/login', { replace: true });
  };

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Clinic Space</h1>
        <div className="dashboard-user">
          <span>
            {user?.firstName} {user?.lastName}
            {user?.roleDescription && <small> ({user.roleDescription})</small>}
          </span>
          <button onClick={handleSignOut}>Sign Out</button>
        </div>
      </header>
      <main className="dashboard-content">
        <h2>Dashboard</h2>
        <p>Welcome, {user?.firstName}!</p>
      </main>
    </div>
  );
}

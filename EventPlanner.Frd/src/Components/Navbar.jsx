import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { showToast } from './Toast';
import authService from '../Services/auth';
import './Navbar.css';

function Navbar() {
  const [showDropdown, setShowDropdown] = useState(false);
  const navigate = useNavigate();
  const user = authService.getUser();

  const handleLogout = () => {
    authService.logout();
    showToast('Logged out successfully', 'info');
    navigate('/login');
  };



  return (
    <nav className="navbar">
      <div className="navbar-brand">
        <div className="brand-logo">
          <span className="brand-name">ARYAN INDUSTRIES LTD.</span>
          <span className="brand-tagline">Excellence in Every Detail</span>
        </div>
      </div>

      <div className="navbar-user">
        <div className="user-info">
          <span className="user-name">{user?.firstName} {user?.lastName}</span>
          <span className="user-role">{user?.role}</span>
        </div>
        <button onClick={handleLogout} className="logout-btn">
          Logout
        </button>
      </div>
    </nav>
  );
}

export default Navbar;
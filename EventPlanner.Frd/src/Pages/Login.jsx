import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import Toast, { showToast } from '../Components/Toast';
import authService from '../Services/auth';
import './Login.css';

function Login() {
  const [formData, setFormData] = useState({ email: '', password: '' });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  // Basic validation
  const validateForm = () => {
    const newErrors = {};
    if (!formData.email.trim()) newErrors.email = 'Email is required';
    else if (!/\S+@\S+\.\S+/.test(formData.email)) newErrors.email = 'Email is invalid';

    if (!formData.password.trim()) newErrors.password = 'Password is required';
    else if (formData.password.length < 6) newErrors.password = 'Minimum 6 characters';

    return newErrors;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const validationErrors = validateForm();
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors);
      return;
    }

    setLoading(true);
    setErrors({});
    try {
      const result = await authService.login(formData.email, formData.password);
      if (result.success) {
        showToast('Login successful!', 'success');
        const user = authService.getUser();
        if (user.role === 'Admin') {
          navigate('/admin');
        } else if (user.role === 'Organizer') {
          navigate('/organizer');
        } else {
          navigate('/home');
        }
      } else {
        showToast(result.error || 'Login failed', 'error');
        setErrors({ general: result.error || 'Login failed' });
      }
    } catch (err) {
      showToast(err.message || 'Login failed', 'error');
      setErrors({ general: err.message || 'Login failed' });
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    if (errors[e.target.name]) setErrors({ ...errors, [e.target.name]: '' });
  };

  return (
    <>
      <Toast />
      <div className="login-container">
      <h2>Welcome Back</h2>

      <form className="login-form" onSubmit={handleSubmit}>

        <div className="form-group">
          <input
            type="email"
            name="email"
            className="form-input"
            placeholder=" "
            value={formData.email}
            onChange={handleChange}
            autoComplete="username"
          />
          <label>Email</label>
        </div>
        {errors.email && <div className="error-message">{errors.email}</div>}

        <div className="form-group">
          <input
            type="password"
            name="password"
            className="form-input"
            placeholder=" "
            value={formData.password}
            onChange={handleChange}
            autoComplete="current-password"
          />
          <label>Password</label>
        </div>
        {errors.password && <div className="error-message">{errors.password}</div>}

        {errors.general && <div className="error-message">{errors.general}</div>}

        <button
          type="submit"
          className="login-button"
          disabled={loading}
        >
          {loading ? 'Logging in...' : 'Login'}
        </button>
      </form>

      <p className="register-link">
        Don't have an account? <Link to="/register">Register</Link>
      </p>
      </div>
    </>
  );
}

export default Login;

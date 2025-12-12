import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import Toast, { showToast } from '../Components/Toast';
import authService from '../Services/auth';
import './Register.css';

function Register() {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    confirmPassword: ''
  });
  
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  // -----------------------------------
  // VALIDATION
  // -----------------------------------
  const validateForm = () => {
    const newErrors = {};

    if (!formData.firstName.trim()) newErrors.firstName = 'First name is required';
    if (!formData.lastName.trim()) newErrors.lastName = 'Last name is required';

    if (!formData.email.trim()) newErrors.email = 'Email is required';
    else if (!/\S+@\S+\.\S+/.test(formData.email)) newErrors.email = 'Email is invalid';

    if (!formData.password.trim()) newErrors.password = 'Password is required';
    else if (formData.password.length < 6) newErrors.password = 'Minimum 6 characters';

    if (!formData.confirmPassword.trim()) newErrors.confirmPassword = 'Confirm your password';
    else if (formData.password !== formData.confirmPassword)
      newErrors.confirmPassword = 'Passwords do not match';

    return newErrors;
  };

  // -----------------------------------
  // SUBMIT
  // -----------------------------------
  const handleSubmit = async (e) => {
    e.preventDefault();

    const validationErrors = validateForm();
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors);
      return;
    }

    setLoading(true);
    setErrors({});
    const { confirmPassword, ...userData } = formData;

    const result = await authService.register(userData);

    if (result.success) {
      showToast('Account created successfully! Please login.', 'success');
      navigate('/login');
    } else {
      showToast(result.error || 'Registration failed', 'error');
      setErrors({ general: result.error });
    }

    setLoading(false);
  };

  // -----------------------------------
  // INPUT CHANGE HANDLER
  // -----------------------------------
  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });

    if (errors[e.target.name]) {
      setErrors({ ...errors, [e.target.name]: '' });
    }
  };

  return (
    <>
      <Toast />
      <div className="register-container">
      <h2>Create Account</h2>

      <form className="register-form" onSubmit={handleSubmit}>

        {/* FIRST NAME */}
        <div className="form-group">
          <input
            type="text"
            name="firstName"
            className="form-input"
            placeholder=" "
            value={formData.firstName}
            onChange={handleChange}
          />
          <label>First Name</label>
        </div>
        {errors.firstName && <div className="error-message">{errors.firstName}</div>}

        {/* LAST NAME */}
        <div className="form-group">
          <input
            type="text"
            name="lastName"
            className="form-input"
            placeholder=" "
            value={formData.lastName}
            onChange={handleChange}
          />
          <label>Last Name</label>
        </div>
        {errors.lastName && <div className="error-message">{errors.lastName}</div>}

        {/* EMAIL */}
        <div className="form-group">
          <input
            type="email"
            name="email"
            className="form-input"
            placeholder=" "
            value={formData.email}
            onChange={handleChange}
          />
          <label>Email</label>
        </div>
        {errors.email && <div className="error-message">{errors.email}</div>}

        {/* PASSWORD */}
        <div className="form-group">
          <input
            type="password"
            name="password"
            className="form-input"
            placeholder=" "
            value={formData.password}
            onChange={handleChange}
          />
          <label>Password</label>
        </div>
        {errors.password && <div className="error-message">{errors.password}</div>}

        {/* CONFIRM PASSWORD */}
        <div className="form-group">
          <input
            type="password"
            name="confirmPassword"
            className="form-input"
            placeholder=" "
            value={formData.confirmPassword}
            onChange={handleChange}
          />
          <label>Confirm Password</label>
        </div>
        {errors.confirmPassword && <div className="error-message">{errors.confirmPassword}</div>}

        {/* GENERAL ERROR */}
        {errors.general && <div className="error-message">{errors.general}</div>}

        {/* SUBMIT BUTTON */}
        <button 
          type="submit"
          disabled={loading}
          className="register-button"
        >
          {loading ? 'Creating Account...' : 'Register'}
        </button>
      </form>

      <p className="login-link">
        Already have an account? <Link to="/login">Login</Link>
      </p>
      </div>
    </>
  );
}

export default Register;

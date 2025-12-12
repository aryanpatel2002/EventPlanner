import apiService from './api';

class AuthService {
  constructor() {
    this.token = localStorage.getItem('token');
    this.user = JSON.parse(localStorage.getItem('user') || 'null');
    
    if (this.token) {
      apiService.setToken(this.token);
    }
  }

  decodeJWT(token) {
    try {
      const payload = token.split('.')[1];
      const decoded = JSON.parse(atob(payload));
      console.log('JWT decoded:', decoded);
      return decoded;
    } catch (error) {
      return null;
    }
  }

  async login(email, password) {
    try {
      const response = await apiService.login(email, password);
      this.token = response.token;
      
      localStorage.setItem('token', this.token);
      apiService.setToken(this.token);
      
      // Decode JWT to get user info
      const decoded = this.decodeJWT(this.token);
      this.user = {
        id: decoded?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
        email: decoded?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || email,
        firstName: decoded?.firstName || 'User',
        lastName: decoded?.lastName || '',
        role: decoded?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || 'Employee'
      };
      localStorage.setItem('user', JSON.stringify(this.user));
      
      return { success: true, user: this.user };
    } catch (error) {
      return { success: false, error: error.message };
    }
  }

  async register(userData) {
    try {
      const response = await apiService.register(userData);
      return { success: true, message: response.message };
    } catch (error) {
      return { success: false, error: error.message };
    }
  }

  logout() {
    this.token = null;
    this.user = null;
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    apiService.setToken(null);
  }

  isAuthenticated() {
    return !!this.token;
  }

  getUser() {
    return this.user;
  }

  getToken() {
    return this.token;
  }
}

export default new AuthService();
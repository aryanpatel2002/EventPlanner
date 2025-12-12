const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5081';

class ApiService {
  constructor() {
    this.baseURL = API_BASE_URL;
    this.token = null;
  }

  setToken(token) {
    this.token = token;
  }

  async request(endpoint, options = {}) {
    const url = `${this.baseURL}${endpoint}`;
    const config = {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers,
      },
      ...options,
    };

    if (this.token) {
      config.headers.Authorization = `Bearer ${this.token}`;
    }

    const response = await fetch(url, config);
    
    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(errorText || `HTTP error! status: ${response.status}`);
    }
    
    const contentType = response.headers.get('content-type');
    if (contentType && contentType.includes('application/json')) {
      return response.json();
    } else {
      const text = await response.text();
      return { message: text };
    }
  }

  // Auth endpoints
  async login(email, password) {
    const loginData = { Email: email, Password: password };
    console.log('Sending login data:', JSON.stringify(loginData, null, 2));
    return this.request('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify(loginData),
    });
  }

  async register(userData) {
    const pascalCaseData = {
      Email: userData.email,
      Password: userData.password,
      FirstName: userData.firstName,
      LastName: userData.lastName
    };
    console.log('Sending registration data:', JSON.stringify(pascalCaseData, null, 2));
    return this.request('/api/auth/register', {
      method: 'POST',
      body: JSON.stringify(pascalCaseData),
    });
  }

  // Events endpoints
  async getEvents() {
    return this.request('/api/events');
  }

  async getEvent(id) {
    return this.request(`/api/events/${id}`);
  }

  async createEvent(eventData) {
    const pascalCaseData = {
      Title: eventData.title,
      Description: eventData.description,
      Location: eventData.location,
      StartAt: new Date(eventData.startAt).toISOString(),
      EndAt: new Date(eventData.endAt).toISOString(),
      IsPublic: eventData.isPublic || true
    };
    return this.request('/api/events', {
      method: 'POST',
      body: JSON.stringify(pascalCaseData),
    });
  }

  // RSVP endpoints
  async createRSVP(eventId, status, note = '') {
    const requestData = { Status: status, Note: note };
    console.log('Sending RSVP:', requestData);
    return this.request(`/api/rsvp/${eventId}`, {
      method: 'POST',
      body: JSON.stringify(requestData),
    });
  }

  // User endpoints
  async getUsers() {
    return this.request('/api/users');
  }

  getCurrentUserId() {
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    return user.id;
  }

  // Admin endpoints
  async updateUserRole(userId, role) {
    console.log(`API: Updating user ${userId} to role ${role}`);
    if (role === 'Organizer') {
      console.log(`API: Calling promote endpoint for user ${userId}`);
      return this.request(`/api/admin/promote/${userId}`, {
        method: 'POST',
      });
    } else if (role === 'Admin') {
      console.log(`API: Calling promote-admin endpoint for user ${userId}`);
      return this.request(`/api/admin/promote-admin/${userId}`, {
        method: 'POST',
      });
    } else if (role === 'Employee') {
      console.log(`API: Calling demote endpoint for user ${userId}`);
      return this.request(`/api/admin/demote/${userId}`, {
        method: 'POST',
      });
    }
    throw new Error('Invalid role specified');
  }

  async deleteEvent(eventId) {
  const payload = { EventId: eventId }; 

  return this.request('/api/events', {
    method: 'DELETE',
    body: JSON.stringify(payload),
    headers: { 'Content-Type': 'application/json' }
  });
}

  async updateEvent(eventId, eventData) {
    const pascalCaseData = {
      Title: eventData.title,
      Description: eventData.description,
      Location: eventData.location,
      StartAt: new Date(eventData.startAt).toISOString(),
      EndAt: new Date(eventData.endAt).toISOString(),
      IsPublic: eventData.isPublic || true
    };
    console.log('Sending update event data:', JSON.stringify(pascalCaseData, null, 2));
    return this.request(`/api/events/${eventId}`, {
      method: 'PUT',
      body: JSON.stringify(pascalCaseData),
    });
  }

  // Attachment endpoints
  async getAttachments() {
    return this.request('/api/attachments');
  }

  async getAttachment(id) {
    return this.request(`/api/attachments/${id}`);
  }

  async createAttachment(attachmentData) {
    const pascalCaseData = {
      EventId: attachmentData.eventId,
      FileName: attachmentData.fileName,
      ContentType: attachmentData.contentType,
      Size: attachmentData.size,
      Url: attachmentData.url
    };
    return this.request('/api/attachments', {
      method: 'POST',
      body: JSON.stringify(pascalCaseData),
    });
  }

  async updateAttachment(id, attachmentData) {
    const pascalCaseData = {
      FileName: attachmentData.fileName,
      ContentType: attachmentData.contentType,
      Size: attachmentData.size,
      Url: attachmentData.url
    };
    return this.request(`/api/attachments/${id}`, {
      method: 'PUT',
      body: JSON.stringify(pascalCaseData),
    });
  }

  async deleteAttachment(id) {
    return this.request(`/api/attachments/${id}`, {
      method: 'DELETE',
    });
  }
}

export default new ApiService();
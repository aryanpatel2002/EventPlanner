import { useState, useEffect } from 'react';
import Navbar from '../../Components/Navbar';
import Toast, { showToast } from '../../Components/Toast';
import DashboardEventCard from '../../Components/DashboardEventCard';
import apiService from '../../Services/api';
import './AdminDashboard.css';

function AdminDashboard() {
  const [users, setUsers] = useState([]);
  const [events, setEvents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showEditForm, setShowEditForm] = useState(false);
  const [editingEvent, setEditingEvent] = useState(null);
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    location: '',
    startAt: '',
    endAt: ''
  });

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [usersData, eventsData] = await Promise.all([
        apiService.getUsers(),
        apiService.getEvents()
      ]);
      setUsers(usersData || []);
      setEvents(eventsData || []);
    } catch (err) {
      showToast('Failed to load data', 'error');
    } finally {
      setLoading(false);
    }
  };

  const promoteUser = async (userId, role) => {
    try {
      await apiService.updateUserRole(userId, role);
      showToast('User role updated successfully', 'success');
      fetchData();
    } catch (err) {
      showToast('Failed to update user role', 'error');
    }
  };

  const deleteEvent = async (eventId) => {
    try {
      await apiService.deleteEvent(eventId);
      showToast('Event deleted successfully', 'success');
      fetchData();
    } catch (err) {
      showToast('Failed to delete event', 'error');
    }
  };

  const editEvent = (event) => {
    setEditingEvent(event);
    setFormData({
      title: event.title,
      description: event.description,
      location: event.location,
      startAt: event.startAt.slice(0, 16),
      endAt: event.endAt?.slice(0, 16) || ''
    });
    setShowEditForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    const startDate = new Date(formData.startAt);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    
    if (startDate < today) {
      showToast('Event date cannot be in the past', 'error');
      return;
    }
    
    try {
      await apiService.updateEvent(editingEvent.id, formData);
      showToast('Event updated successfully', 'success');
      setShowEditForm(false);
      setEditingEvent(null);
      setFormData({ title: '', description: '', location: '', startAt: '', endAt: '' });
      fetchData();
    } catch (err) {
      showToast('Failed to update event', 'error');
    }
  };

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  if (loading) return <div className="loading">Loading...</div>;

  return (
    <div className="admin-dashboard">
      <Toast />
      <Navbar />
      <div className="dashboard-content">
        <h1>Admin Dashboard</h1>
        


        {showEditForm && (
          <div className="modal">
            <div className="modal-content">
              <h2>Edit Event</h2>
              <form onSubmit={handleSubmit}>
                <input
                  type="text"
                  name="title"
                  placeholder="Event Title"
                  value={formData.title}
                  onChange={handleChange}
                  required
                />
                <textarea
                  name="description"
                  placeholder="Event Description"
                  value={formData.description}
                  onChange={handleChange}
                  required
                />
                <input
                  type="text"
                  name="location"
                  placeholder="Location"
                  value={formData.location}
                  onChange={handleChange}
                  required
                />
                <input
                  type="datetime-local"
                  name="startAt"
                  value={formData.startAt}
                  onChange={handleChange}
                  min={new Date().toISOString().slice(0, 16)}
                  required
                />
                <input
                  type="datetime-local"
                  name="endAt"
                  value={formData.endAt}
                  onChange={handleChange}
                />
                <div className="form-actions">
                  <button type="submit">Update</button>
                  <button 
                    type="button" 
                    onClick={() => {
                      setShowEditForm(false);
                      setEditingEvent(null);
                      setFormData({ title: '', description: '', location: '', startAt: '', endAt: '' });
                    }}
                  >
                    Cancel
                  </button>
                </div>
              </form>
            </div>
          </div>
        )}

        <div className="dashboard-sections">
          <section className="users-section">
            <h2>User Management</h2>
            <div className="users-table">
              <table>
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Role</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {users.map(user => (
                    <tr key={user.id}>
                      <td>{user.firstName} {user.lastName}</td>
                      <td>{user.email}</td>
                      <td>{user.role}</td>
                      <td>
                        <select 
                          value={user.role} 
                          onChange={(e) => promoteUser(user.id, e.target.value)}
                        >
                          <option value="Employee">Employee</option>
                          <option value="Organizer">Organizer</option>
                          <option value="Admin">Admin</option>
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>

          <section className="events-section">
            <h2>Event Management</h2>
            <div className="events-grid">
              {events.map(event => (
                <DashboardEventCard
                  key={event.id}
                  event={event}
                  onEdit={editEvent}
                  onDelete={deleteEvent}
                />
              ))}
            </div>
          </section>
        </div>
      </div>
    </div>
  );
}

export default AdminDashboard;
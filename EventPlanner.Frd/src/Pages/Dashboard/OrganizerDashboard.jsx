import { useState, useEffect } from 'react';
import Navbar from '../../Components/Navbar';
import Toast, { showToast } from '../../Components/Toast';
import DashboardEventCard from '../../Components/DashboardEventCard';
import apiService from '../../Services/api';
import './OrganizerDashboard.css';

function OrganizerDashboard() {
  const [events, setEvents] = useState([]);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [editingEvent, setEditingEvent] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    location: '',
    startAt: '',
    endAt: ''
  });
  const [attachments, setAttachments] = useState([]);
  const [uploading, setUploading] = useState(false);

  useEffect(() => {
    fetchEvents();
  }, []);

  const fetchEvents = async () => {
    try {
      const data = await apiService.getEvents();
      setEvents(data || []);
    } catch (err) {
      showToast('Failed to load events', 'error');
    } finally {
      setLoading(false);
    }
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
      let eventId;
      if (editingEvent) {
        await apiService.updateEvent(editingEvent.id, formData);
        eventId = editingEvent.id;
        showToast('Event updated successfully', 'success');
      } else {
        const newEvent = await apiService.createEvent(formData);
        eventId = newEvent.id;
        showToast('Event created successfully', 'success');
      }

      for (const attachment of attachments) {
        await apiService.createAttachment({
          eventId,
          fileName: attachment.fileName,
          contentType: attachment.contentType,
          size: attachment.size,
          url: attachment.url
        });
      }

      setShowCreateForm(false);
      setEditingEvent(null);
      setFormData({ title: '', description: '', location: '', startAt: '', endAt: '' });
      setAttachments([]);
      fetchEvents();
    } catch (err) {
      showToast('Failed to save event', 'error');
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
    setShowCreateForm(true);
  };

  const deleteEvent = async (eventId) => {
    try {
      await apiService.deleteEvent(eventId);
      showToast('Event deleted successfully', 'success');
      fetchEvents();
    } catch (err) {
      showToast('Failed to delete event', 'error');
    }
  };

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleFileUpload = async (e) => {
    const files = Array.from(e.target.files);
    setUploading(true);
    
    try {
      const uploadPromises = files.map(async (file) => {
        return new Promise((resolve) => {
          const reader = new FileReader();
          reader.onload = (event) => {
            const result = {
              fileName: file.name,
              contentType: file.type,
              size: file.size,
              url: event.target.result // base64 data URL
            };

            resolve(result);
          };
          reader.readAsDataURL(file);
        });
      });
      
      const uploadedFiles = await Promise.all(uploadPromises);
      setAttachments(prev => [...prev, ...uploadedFiles]);
    } catch (err) {
      showToast('Failed to upload files', 'error');
    } finally {
      setUploading(false);
    }
  };

  const removeAttachment = (index) => {
    setAttachments(prev => prev.filter((_, i) => i !== index));
  };

  if (loading) return <div className="loading">Loading...</div>;

  return (
    <div className="organizer-dashboard">
      <Toast />
      <Navbar />
      <div className="dashboard-content">
        <div className="dashboard-header">
          <h1>Organizer Dashboard</h1>
          <hr className='margin'/>
          <button 
            onClick={() => setShowCreateForm(true)}
            className="create-btn"
          >
            Create Event
          </button>
          <hr className='margin'/>
        </div>



        {showCreateForm && (
          <div className="modal">
            <div className="modal-content">
              <h2>{editingEvent ? 'Edit Event' : 'Create New Event'}</h2>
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
                
                <div className="attachment-section">
                  <label>Attachments:</label>
                  <input
                    type="file"
                    multiple
                    onChange={handleFileUpload}
                    accept="image/*,.pdf,.doc,.docx,.txt"
                    disabled={uploading}
                  />
                  {uploading && <span className="uploading">Uploading...</span>}
                  
                  {attachments.length > 0 && (
                    <div className="attachments-preview">
                      {attachments.map((attachment, index) => (
                        <div key={index} className="attachment-item">
                          <span className="attachment-name">{attachment.fileName}</span>
                          <button
                            type="button"
                            onClick={() => removeAttachment(index)}
                            className="remove-attachment"
                          >
                            ×
                          </button>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
                <div className="form-actions">
                  <button type="submit">{editingEvent ? 'Update' : 'Create'}</button>
                  <button 
                    type="button" 
                    onClick={() => {
                      setShowCreateForm(false);
                      setEditingEvent(null);
                      setFormData({ title: '', description: '', location: '', startAt: '', endAt: '' });
                      setAttachments([]);
                    }}
                  >
                    Cancel
                  </button>
                </div>
              </form>
            </div>
          </div>
        )}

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
      </div>
    </div>
  );
}

export default OrganizerDashboard;
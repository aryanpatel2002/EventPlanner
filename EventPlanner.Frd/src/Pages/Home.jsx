import { useState, useEffect, useRef, useCallback } from 'react';
import Navbar from '../Components/Navbar';
import EventCard from '../Components/EventCard';
import Toast, { showToast } from '../Components/Toast';
import apiService from '../Services/api';
import './Home.css';

function Home() {
  const [events, setEvents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const inFlightRef = useRef(null);

  useEffect(() => {
    let cancelled = false;

    const fetchEventsInternal = async () => {
      try {
        setLoading(true);
        setError('');
        
        if (!inFlightRef.current) {
          inFlightRef.current = apiService.getEvents();
        }

        const data = await inFlightRef.current;
        
        if (!cancelled) {
          setEvents(Array.isArray(data) ? data : (data?.data ?? []));
        }
      } catch (err) {
        if (!cancelled) showToast('Failed to load events', 'error');
      } finally {
        inFlightRef.current = null;
        if (!cancelled) setLoading(false);
      }
    };

    fetchEventsInternal();

    return () => {
      cancelled = true;
      inFlightRef.current = null;
    };
  }, []);

  const rsvpInFlightRef = useRef(new Set());

  const handleRSVP = useCallback(async (eventId, status) => {
    const rsvpKey = `${eventId}-${status}`;
    
    if (rsvpInFlightRef.current.has(rsvpKey)) {
      return;
    }

    try {
      rsvpInFlightRef.current.add(rsvpKey);

      if (status !== null) {
        await apiService.createRSVP(eventId, status);
        showToast('RSVP updated successfully', 'success');
      }

      setEvents(prevEvents =>
        prevEvents.map(event => {
          if (event.id === eventId) {
            const updatedRsvps = event.rsvps ? [...event.rsvps] : [];
            const userId = apiService.getCurrentUserId();
            const userRsvpIndex = updatedRsvps.findIndex(r => String(r.userId) === String(userId));

            if (status === null) {
              if (userRsvpIndex >= 0) updatedRsvps.splice(userRsvpIndex, 1);
            } else {
              const newRsvp = { userId, status };
              if (userRsvpIndex >= 0) updatedRsvps[userRsvpIndex] = newRsvp;
              else updatedRsvps.push(newRsvp);
            }

            return { ...event, rsvps: updatedRsvps };
          }
          return event;
        })
      );
    } catch (err) {
      showToast('Failed to update RSVP', 'error');
      throw err;
    } finally {
      rsvpInFlightRef.current.delete(rsvpKey);
    }
  }, []);

  if (loading) return <div className="loading">Loading events...</div>;

  return (
    <div className="home">
      <Toast />
      <Navbar />
      <div className="home-content">
        <header className="home-header">
          <div>
            <h1>Company Events</h1>
            <hr className='margin'/>
          </div>
        </header>

        {error && <div className="error-message">{error}</div>}

        <div className="events-grid">
          {events.map(event => (
            <EventCard
              key={event.id}
              event={event}
              onRSVP={handleRSVP}
            />
          ))}
        </div>

        {events.length === 0 && !loading && (
          <div className="no-events">No events available</div>
        )}
      </div>
    </div>
  );
}

export default Home;

import { useState, useEffect, useRef } from 'react';
import authService from '../Services/auth';
import './EventCard.css';

function EventCard({ event, onRSVP }) {
  const [userRsvp, setUserRsvp] = useState(null);
  const user = authService.getUser();
  const rsvpInFlightRef = useRef(false);
  


  useEffect(() => {
    const current = event.rsvps?.find(r => String(r.userId) === String(user?.id));
    const status = current?.status || null;
    setUserRsvp(status);
  }, [event.rsvps, user?.id]);

  const handleRSVP = async (status) => {
    if (rsvpInFlightRef.current) {
      return;
    }

    const prev = userRsvp;
    const next = prev === status ? null : status;

    try {
      rsvpInFlightRef.current = true;
      setUserRsvp(next);
      await onRSVP(event.id, next);
    } catch (err) {
      setUserRsvp(prev);
      throw err;
    } finally {
      rsvpInFlightRef.current = false;
    }
  };

  const cardClass = userRsvp === 'Accepted' ? 'event-card card-accepted'
                    : userRsvp === 'Declined' ? 'event-card card-declined'
                    : userRsvp === 'Pending' ? 'event-card card-pending'
                    : 'event-card';

  const acceptSelected = userRsvp === 'Accepted';
  const declineSelected = userRsvp === 'Declined';
  const pendingSelected = userRsvp === 'Pending';



  const imageAttachments = event.attachments?.filter(att => 
    (att.contentType?.startsWith('image/') || 
    /\.(jpg|jpeg|png|gif|webp|svg)$/i.test(att.fileName)) &&
    !att.url?.startsWith('blob:') // Exclude broken blob URLs
  ) || [];

  const nonImageAttachments = event.attachments?.filter(att => 
    !att.contentType?.startsWith('image/') && 
    !/\.(jpg|jpeg|png|gif|webp|svg)$/i.test(att.fileName) &&
    !att.url?.startsWith('blob:') // Exclude broken blob URLs
  ) || [];

  return (
    <article className={cardClass} role="article" aria-labelledby={`evt-${event.id}-title`}>
      {imageAttachments.length > 0 && (
        <div className="event-images">
          <div className="images-container">
            {imageAttachments.slice(0, 3).map((image, index) => (
              <img
                key={image.id}
                src={image.url}
                alt={`Event image ${index + 1}`}
                className="event-image"
                loading="lazy"
                onError={(e) => {
                  e.target.style.display = 'none';
                }}
              />
            ))}
            {imageAttachments.length > 3 && (
              <div className="more-images">
                +{imageAttachments.length - 3} more
              </div>
            )}
          </div>
        </div>
      )}

      <div className="card-top">
        <h3 id={`evt-${event.id}-title`} className="title">{event.title}</h3>
      </div>

      <p className="event-description">{event.description}</p>

      <div className="event-details">
        <div><strong>Date</strong><span>{new Date(event.startAt).toLocaleDateString()}</span></div>
        <div><strong>Time</strong><span>{new Date(event.startAt).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</span></div>
        <div><strong>Location</strong><span>{event.location || '—'}</span></div>
        <div><strong>Organizer</strong><span>{event.organizer?.fullName || event.organizer?.firstName + ' ' + event.organizer?.lastName || '—'}</span></div>
      </div>

      {nonImageAttachments.length > 0 && (
        <div className="event-attachments">
          <strong>Attachments:</strong>
          <div className="attachments-list">
            {nonImageAttachments.map(attachment => (
              <a
                key={attachment.id}
                href={attachment.url}
                target="_blank"
                rel="noopener noreferrer"
                className="attachment-link"
                title={`Download ${attachment.fileName}`}
              >
                📎 {attachment.fileName}
              </a>
            ))}
          </div>
        </div>
      )}

      <div className="rsvp-actions">
        <button
          onClick={() => handleRSVP('Accepted')}
          className={`rsvp-btn attending ${acceptSelected ? 'selected' : ''}`}
          aria-pressed={acceptSelected}
        >
          <span className="btn-label">
            {acceptSelected ? 'I\'m In ✓' : 'I\'m In'}
          </span>
          <span className="btn-sub">{acceptSelected ? 'Click to change' : 'Count me in'}</span>
        </button>

        <button
          onClick={() => handleRSVP('Pending')}
          className={`rsvp-btn maybe ${pendingSelected ? 'selected' : ''}`}
          aria-pressed={pendingSelected}
        >
          <span className="btn-label">
            {pendingSelected ? 'Not Sure ?' : 'Not Sure'}
          </span>
          <span className="btn-sub">{pendingSelected ? 'Click to change' : 'Maybe'}</span>
        </button>

        <button
          onClick={() => handleRSVP('Declined')}
          className={`rsvp-btn not-attending ${declineSelected ? 'selected' : ''}`}
          aria-pressed={declineSelected}
        >
          <span className="btn-label">
            {declineSelected ? 'Not In' : 'Not In'}
          </span>
          <span className="btn-sub">{declineSelected ? 'Click to change' : 'Sorry'}</span>
        </button>
      </div>
    </article>
  );
}

export default EventCard;
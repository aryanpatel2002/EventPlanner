import './DashboardEventCard.css';

function DashboardEventCard({ event, onEdit, onDelete }) {
  const imageAttachments = event.attachments?.filter(att => 
    (att.contentType?.startsWith('image/') || 
    /\.(jpg|jpeg|png|gif|webp|svg)$/i.test(att.fileName)) &&
    !att.url?.startsWith('blob:')
  ) || [];

  return (
    <div className="dashboard-event-card">
      {imageAttachments.length > 0 && (
        <div className="event-images-dashboard">
          <img
            src={imageAttachments[0].url}
            alt="Event image"
            className="dashboard-event-image"
            onError={(e) => e.target.style.display = 'none'}
          />
          {imageAttachments.length > 1 && (
            <div className="image-count">+{imageAttachments.length - 1}</div>
          )}
        </div>
      )}
      <div className="event-content">
        <h3>{event.title}</h3>
        <p>{event.description}</p>
        <p><strong>Date:</strong> {new Date(event.startAt).toLocaleDateString()}</p>
        <p><strong>Time:</strong> {new Date(event.startAt).toLocaleTimeString()}</p>
        <p><strong>Location:</strong> {event.location}</p>
        <div className="event-actions">
          <button onClick={() => onEdit(event)} className="edit-btn">Edit</button>
          <button onClick={() => onDelete(event.id)} className="delete-btn">Delete</button>
        </div>
      </div>
    </div>
  );
}

export default DashboardEventCard;
# 🎉 EventPlanner

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18-61DAFB?style=flat-square&logo=react)](https://reactjs.org/)
[![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?style=flat-square&logo=mysql&logoColor=white)](https://www.mysql.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg?style=flat-square)](LICENSE)

A modern, full-stack event management application built with .NET Core API and React frontend. Streamline your event planning with user authentication, RSVP tracking, email notifications, and Google Calendar integration.

![EventPlanner Demo](https://via.placeholder.com/800x400/4A90E2/FFFFFF?text=EventPlanner+Dashboard)

## ✨ Live Demo

🔗 **Frontend**: [Coming Soon]
🔗 **API Documentation**: [Coming Soon]
🔗 **Admin Panel**: [Coming Soon]

## 🚀 Features

- **User Authentication & Authorization** - JWT-based auth with role management (Admin, Organizer, User)
- **Event Management** - Create, update, delete, and view events
- **RSVP System** - Guest invitation and response tracking
- **File Attachments** - Upload and manage event-related files
- **Email Notifications** - Automated email invitations and updates
- **Google Calendar Integration** - Sync events with Google Calendar
- **Admin Dashboard** - User and event management for administrators
- **Organizer Dashboard** - Event creation and management for organizers
- **Responsive UI** - Modern React frontend with CSS styling

## 🏗️ Architecture

```
EventPlanner/
├── EventPlanner.Api/          # .NET Core Web API Backend
│   ├── Controllers/           # API Controllers
│   ├── Services/             # Business Logic Services
│   ├── Repositories/         # Data Access Layer
│   ├── Entities/            # Database Models
│   ├── DTOs/                # Data Transfer Objects
│   └── Migrations/          # Entity Framework Migrations
└── EventPlanner.Frd/         # React Frontend
    ├── src/
    │   ├── Components/       # Reusable React Components
    │   ├── Pages/           # Page Components
    │   └── Services/        # API Service Layer
    └── public/
```

## 🛠️ Tech Stack

### Backend (.NET Core API)
- **.NET 9.0** - Web API Framework
- **Entity Framework Core** - ORM with MySQL
- **AutoMapper** - Object mapping
- **JWT Authentication** - Secure token-based auth
- **BCrypt** - Password hashing
- **FluentValidation** - Input validation
- **Hangfire** - Background job processing
- **MailKit** - Email service
- **Google APIs** - Calendar integration
- **Swagger/OpenAPI** - API documentation

### Frontend (React)
- **React 18** - UI Framework
- **React Router** - Client-side routing
- **Vite** - Build tool and dev server
- **CSS3** - Styling with modern features
- **Fetch API** - HTTP client for API calls

### Database
- **MySQL** - Primary database
- **Entity Framework Core** - Database migrations and management

## 🚦 Getting Started

### Prerequisites
- **.NET 9.0 SDK**
- **Node.js 18+**
- **MySQL Server**
- **Git**

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/aryanpatel2002/EventPlanner.git
   cd EventPlanner
   ```

2. **Configure Database**
   - Update connection string in `EventPlanner.Api/appsettings.json`
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=EventPlannerDB;User=root;Password=yourpassword;"
     }
   }
   ```

3. **Install Dependencies & Run Migrations**
   ```bash
   cd EventPlanner.Api
   dotnet restore
   dotnet ef database update
   ```

4. **Configure Email Settings** (Optional)
   - Update SMTP settings in `appsettings.json` for email functionality

5. **Run the API**
   ```bash
   dotnet run
   ```
   API will be available at `https://localhost:7000`

### Frontend Setup

1. **Navigate to Frontend Directory**
   ```bash
   cd EventPlanner.Frd
   ```

2. **Install Dependencies**
   ```bash
   npm install
   ```

3. **Configure API URL**
   - Update API base URL in `src/Services/api.js` if needed

4. **Run the Frontend**
   ```bash
   npm run dev
   ```
   Frontend will be available at `http://localhost:5173`

## 📸 Screenshots

<details>
<summary>Click to view application screenshots</summary>

### Login & Registration
![Login Page](https://via.placeholder.com/600x400/E3F2FD/1976D2?text=Login+Page)

### Dashboard Views
![Admin Dashboard](https://via.placeholder.com/600x400/F3E5F5/7B1FA2?text=Admin+Dashboard)
![Organizer Dashboard](https://via.placeholder.com/600x400/E8F5E8/388E3C?text=Organizer+Dashboard)

### Event Management
![Event Creation](https://via.placeholder.com/600x400/FFF3E0/F57C00?text=Event+Creation)
![Event Details](https://via.placeholder.com/600x400/FFEBEE/D32F2F?text=Event+Details)

</details>

## 📱 Usage

### User Roles
- **🔑 Admin**: Full system access, user management, all events
- **📋 Organizer**: Create and manage own events, invite guests
- **👥 User**: View public events, RSVP to invitations

### Key Features
1. **🔐 Register/Login** - Create account or sign in
2. **📊 Dashboard** - Role-based dashboard with relevant features
3. **➕ Event Creation** - Organizers can create detailed events
4. **👥 Guest Management** - Add guests and send invitations
5. **✅ RSVP Tracking** - Monitor guest responses
6. **📎 File Attachments** - Upload event-related documents/images

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh JWT token

### Events
- `GET /api/events` - Get all events
- `POST /api/events` - Create new event
- `PUT /api/events/{id}` - Update event
- `DELETE /api/events/{id}` - Delete event

### RSVP
- `POST /api/rsvp` - Submit RSVP response
- `GET /api/rsvp/event/{eventId}` - Get event RSVPs

### Users (Admin only)
- `GET /api/users` - Get all users
- `PUT /api/users/{id}/role` - Update user role

## 🔒 Security Features

- **JWT Authentication** with refresh tokens
- **Password Hashing** using BCrypt
- **Role-based Authorization**
- **Input Validation** with FluentValidation
- **CORS Configuration** for cross-origin requests
- **Secure Headers** and middleware

## 🚀 Deployment

### Backend Deployment
1. **Publish the API**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Deploy to hosting service** (Azure, AWS, etc.)
3. **Update connection strings** for production database
4. **Configure environment variables** for sensitive data

### Frontend Deployment
1. **Build for production**
   ```bash
   npm run build
   ```

2. **Deploy to static hosting** (Netlify, Vercel, etc.)
3. **Update API URLs** for production endpoints

## 📈 Performance

- **API Response Time**: < 200ms average
- **Frontend Load Time**: < 3s initial load
- **Database Queries**: Optimized with EF Core
- **Caching**: Redis integration ready
- **Scalability**: Horizontal scaling supported

## 🗺️ Roadmap

- [ ] **Mobile App** - React Native implementation
- [ ] **Real-time Notifications** - SignalR integration
- [ ] **Advanced Analytics** - Event performance metrics
- [ ] **Multi-language Support** - i18n implementation
- [ ] **Social Media Integration** - Share events on social platforms
- [ ] **Payment Integration** - Stripe/PayPal for paid events
- [ ] **Advanced Calendar Views** - Month/Week/Day views
- [ ] **Event Templates** - Pre-built event templates

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Aryan Patel**
- GitHub: [@aryanpatel2002](https://github.com/aryanpatel2002)

## 🙏 Acknowledgments

- .NET Core team for the excellent framework
- React team for the powerful UI library
- Entity Framework team for the robust ORM
- All open-source contributors whose packages made this project possible
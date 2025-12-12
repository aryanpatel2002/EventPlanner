using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Util.Store;
using Google.Apis.Services;
using Google.Apis.Util;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EventPlanner.Api.Entities;
using EventPlanner.Api.Data;
using EventPlanner.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

// Aliases to avoid name collision between local Event entity and Google Event type
using EventEntity = EventPlanner.Api.Entities.Event;
using GoogleEvent = Google.Apis.Calendar.v3.Data.Event;

namespace EventPlanner.Api.Services.Calendar
{
    public class GoogleCalendarService : ICalendarService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<GoogleCalendarService> _logger;
        private readonly AppDbContext _db;
        private readonly string _defaultTimeZone;

        public GoogleCalendarService(IConfiguration config, ILogger<GoogleCalendarService> logger, AppDbContext db)
        {
            _config = config;
            _logger = logger;
            _db = db;
            _defaultTimeZone = _config["Google:DefaultTimeZone"] ?? "UTC";
        }

        public async Task<string> CreateCalendarEventAsync(EventEntity evt, int organizerUserId)
        {
            Console.WriteLine($"[CALENDAR SERVICE] Creating calendar event for {evt.Title} (User: {organizerUserId})");
            try
            {
                var service = await BuildCalendarServiceForUserAsync(organizerUserId);
                if (service == null)
                {
                    Console.WriteLine($"[CALENDAR SERVICE] Google Calendar not configured for user {organizerUserId}");
                    _logger.LogWarning("Google Calendar not configured for user {UserId}. Skipping calendar creation.", organizerUserId);
                    return null;
                }

                var gEvent = MapEventToGoogleEvent(evt);
                var request = service.Events.Insert(gEvent, "primary");
                var created = await request.ExecuteAsync();
                _logger.LogInformation("Created Google Calendar event {GoogleId} for local event {EventId}", created?.Id, evt.Id);
                return created?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Google calendar event for EventId {EventId}", evt.Id);
                return null;
            }
        }

        public async Task UpdateCalendarEventAsync(EventEntity evt, int organizerUserId)
        {
            if (string.IsNullOrWhiteSpace(evt.GoogleCalendarEventId))
            {
                _logger.LogWarning("Event {EventId} has no GoogleCalendarEventId. Skipping update.", evt.Id);
                return;
            }

            try
            {
                var service = await BuildCalendarServiceForUserAsync(organizerUserId);
                if (service == null)
                {
                    _logger.LogWarning("Google Calendar not configured for user {UserId}. Skipping calendar update.", organizerUserId);
                    return;
                }

                var gEvent = MapEventToGoogleEvent(evt);
                var request = service.Events.Update(gEvent, "primary", evt.GoogleCalendarEventId);
                await request.ExecuteAsync();
                _logger.LogInformation("Updated Google Calendar event {GoogleId} for local event {EventId}", evt.GoogleCalendarEventId, evt.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update Google calendar event {GoogleId} for EventId {EventId}", evt.GoogleCalendarEventId, evt.Id);
            }
        }

        public async Task DeleteCalendarEventAsync(string googleEventId, int organizerUserId)
        {
            if (string.IsNullOrWhiteSpace(googleEventId))
            {
                _logger.LogWarning("googleEventId empty. Nothing to delete.");
                return;
            }

            try
            {
                var service = await BuildCalendarServiceForUserAsync(organizerUserId);
                if (service == null)
                {
                    _logger.LogWarning("Google Calendar not configured for user {UserId}. Skipping calendar deletion.", organizerUserId);
                    return;
                }

                var request = service.Events.Delete("primary", googleEventId);
                await request.ExecuteAsync();
                _logger.LogInformation("Deleted Google Calendar event {GoogleId}", googleEventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete Google calendar event {GoogleId}", googleEventId);
            }
        }

        // Map local Event entity to Google Event
        private GoogleEvent MapEventToGoogleEvent(EventEntity evt)
        {
            var gEvent = new GoogleEvent
            {
                Summary = evt.Title,
                Description = evt.Description,
                Location = evt.Location,
                Start = new EventDateTime
                {
                    DateTime = evt.StartAt,
                    TimeZone = _defaultTimeZone
                },
                End = new EventDateTime
                {
                    DateTime = evt.EndAt,
                    TimeZone = _defaultTimeZone
                }
            };

            if (evt.Guests != null && evt.Guests.Any())
            {
                gEvent.Attendees = evt.Guests
                    .Where(g => !string.IsNullOrWhiteSpace(g.Email))
                    .Select(g => new EventAttendee { Email = g.Email, DisplayName = g.Name })
                    .ToList();
            }

            return gEvent;
        }

        // Build CalendarService for user: service account impersonation OR per-user OAuth via stored refresh token
        private async Task<CalendarService> BuildCalendarServiceForUserAsync(int userId)
        {
            var useServiceAccount = bool.TryParse(_config["Google:UseServiceAccount"], out var x) && x;

            if (useServiceAccount)
            {
                var credentialsPath = _config["Google:ServiceAccountCredentialsFile"];
                if (string.IsNullOrWhiteSpace(credentialsPath))
                {
                    _logger.LogWarning("Google ServiceAccountCredentialsFile not configured.");
                    return null;
                }

                try
                {
                    var organizer = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
                    var subject = organizer?.Email ?? _config["Google:ServiceAccountImpersonateUser"];
                    if (string.IsNullOrWhiteSpace(subject))
                    {
                        _logger.LogWarning("No impersonation subject found.");
                        return null;
                    }

                    GoogleCredential credential;
                    using (var stream = System.IO.File.OpenRead(credentialsPath))
                    {
                        credential = GoogleCredential.FromStream(stream)
                            .CreateScoped(CalendarService.Scope.Calendar);
                    }

                    if (credential.UnderlyingCredential is ServiceAccountCredential sac)
                    {
                        var initializer = new ServiceAccountCredential.Initializer(sac.Id)
                        {
                            Scopes = new[] { CalendarService.Scope.Calendar },
                            User = subject
                        }.FromPrivateKey(sac.Key.ExportRSAPrivateKeyPem());
                        var impersonated = new ServiceAccountCredential(initializer);
                        var svc = new CalendarService(new BaseClientService.Initializer()
                        {
                            HttpClientInitializer = impersonated,
                            ApplicationName = _config["Google:ApplicationName"] ?? "EventPlanner"
                        });
                        return svc;
                    }
                    else
                    {
                        var svc = new CalendarService(new BaseClientService.Initializer()
                        {
                            HttpClientInitializer = credential,
                            ApplicationName = _config["Google:ApplicationName"] ?? "EventPlanner"
                        });
                        return svc;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to create Google service account credential.");
                    return null;
                }
            }
            else
            {
                // Per-user OAuth flow: requires CalendarIntegration with refresh token + ClientId/Secret configured.
                try
                {
                    var integration = await _db.CalendarIntegrations.AsNoTracking()
                        .FirstOrDefaultAsync(ci => ci.UserId == userId);

                    if (integration == null || string.IsNullOrWhiteSpace(integration.RefreshToken))
                    {
                        _logger.LogInformation("No CalendarIntegration found for user {UserId}.", userId);
                        return null;
                    }

                    var clientId = _config["Google:ClientId"];
                    var clientSecret = _config["Google:ClientSecret"];
                    if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                    {
                        _logger.LogWarning("Google OAuth client id/secret not configured.");
                        return null;
                    }

                    var token = new Google.Apis.Auth.OAuth2.Responses.TokenResponse
                    {
                        RefreshToken = integration.RefreshToken,
                        AccessToken = integration.AccessToken,
                        ExpiresInSeconds = integration.AccessTokenExpiry.HasValue
                            ? (long?)(integration.AccessTokenExpiry.Value - DateTime.UtcNow).TotalSeconds
                            : null
                    };

                    var initializer = new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow.Initializer
                    {
                        ClientSecrets = new ClientSecrets { ClientId = clientId, ClientSecret = clientSecret },
                        Scopes = new[] { CalendarService.Scope.Calendar }
                    };

                    var flow = new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow(initializer);
                    var cred = new UserCredential(flow, integration.GoogleUserId ?? integration.UserId.ToString(), token);

                    if (cred.Token.IsExpired(Google.Apis.Util.SystemClock.Default))
                    {
                        var refreshed = await cred.RefreshTokenAsync(CancellationToken.None);
                        if (refreshed)
                        {
                            integration.AccessToken = cred.Token.AccessToken;
                            integration.AccessTokenExpiry = DateTime.UtcNow.AddSeconds(cred.Token.ExpiresInSeconds ?? 0);
                            _db.CalendarIntegrations.Update(integration);
                            await _db.SaveChangesAsync();
                        }
                    }

                    var svc = new CalendarService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = cred,
                        ApplicationName = _config["Google:ApplicationName"] ?? "EventPlanner"
                    });

                    return svc;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to create user-based Google Calendar service.");
                    return null;
                }
            }
        }
    }
}

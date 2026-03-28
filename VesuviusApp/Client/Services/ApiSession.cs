using Blazored.LocalStorage;
using VesuviusApp.Shared.HelperModels;
using VesuviusApp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace VesuviusApp.Client.Services
{
    public class ApiSession
    {
        public HttpClient HttpClient { get; set; }
        public ILocalStorageService LocalStorage { get; }
        public ISyncLocalStorageService SyncLocalStorage { get; }
        public string SessionId { get; set; }

        private static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            IgnoreReadOnlyProperties = true,
        };

        public ApiSession(HttpClient httpClient, ILocalStorageService localStorage, ISyncLocalStorageService syncLocalStorage)
        {
            HttpClient = httpClient;
            LocalStorage = localStorage;
            SyncLocalStorage = syncLocalStorage;
            SessionId = syncLocalStorage.GetItem<string>("sessionId");
        }

        public async Task<Session> GetCurrentSessionAsync()
        {
            //if (string.IsNullOrWhiteSpace(SessionId))
            //{
            SessionId = await LocalStorage.GetItemAsync<string>("sessionId");
            //}
            if (!string.IsNullOrWhiteSpace(SessionId))
            {
                var response = await HttpClient.GetFromJsonAsync<ODataApiResponse<Session>>($"odata/session/?$expand=User&$filter= Id eq {SessionId}");
                Session session = response.Value.FirstOrDefault();
                return session;
            }
            return null;
        }

        public async Task<SessionResult<Users>> GetUser()
        {
            //if (string.IsNullOrWhiteSpace(SessionId))
            //{
            SessionId = await LocalStorage.GetItemAsync<string>("sessionId");
            //}
            if (!string.IsNullOrWhiteSpace(SessionId))
            {
                try
                {
                    var loginExpiration = await HttpClient.GetStringAsync("api/appsettings/LoginExpiration");
                    var split = loginExpiration.Split(" "); //Dividir el número de la unidad de medida (11 h)
                    string measureUnit = split[1];
                    int amount = int.Parse(split[0]);
                    var session = await GetCurrentSessionAsync();
                    if (session is not null)
                    {
                        if (IsSessionValid(session, GetExpirationDateTime(session.LoginDateTime, amount, measureUnit)))
                        {
                            return new SessionResult<Users>() { Value = session.User, ErrorMessage = null };
                        }
                        await CloseSession(); //if session is not valid, close session
                        return new SessionResult<Users>() { Value = null, ErrorMessage = "Session Expired" }; ;
                    }
                    return new SessionResult<Users>() { Value = null, ErrorMessage = "Session Not Found" }; ;
                }
                catch (Exception ex)
                {
                    return new SessionResult<Users>() { Value = null, ErrorMessage = ex.ToString() };
                }
            }
            //return null if it is not possible to get user name
            return new SessionResult<Users>() { Value = null, ErrorMessage = "Session Not Found" };
        }

        public async Task<SessionResult<string>> GetUserName()
        {
            var result = await GetUser();
            return new SessionResult<string>() { Value = result.Value?.UserName, ErrorMessage = result.ErrorMessage }; ;
        }

        /// <summary>
        /// Close current session setting LogOut datetime
        /// </summary>
        /// <returns>true if session was updated correctly, false otherwise</returns>
        public async Task<bool> CloseSession()
        {
            //if (string.IsNullOrWhiteSpace(SessionId))
            //{
            SessionId = await LocalStorage.GetItemAsync<string>("sessionId");
            //}
            if (!string.IsNullOrWhiteSpace(SessionId))
            {
                var currentSession = await GetCurrentSessionAsync();
                currentSession = currentSession with
                {
                    LogoutDateTime = DateTime.Now,
                    User = null //Nullear User porque no se requiere actualizar nada del registro del usuario
                };
                if (currentSession is not null)
                {
                    await LocalStorage.RemoveItemAsync("sessionId");

                    var userId = await LocalStorage.GetItemAsync<string>("userId");
                    if (!string.IsNullOrEmpty(userId))
                    {
                        await LocalStorage.RemoveItemAsync("userId");
                    }

                    var userLogin = await LocalStorage.GetItemAsync<string>("UserLogin");
                    if (!string.IsNullOrEmpty(userLogin))
                    {
                        await LocalStorage.RemoveItemAsync("UserLogin");
                    }

                    var response = await HttpClient.PutAsJsonAsync($"odata/session/{currentSession.Id}", currentSession, jsonSerializerOptions);
                    return response.IsSuccessStatusCode;
                }
                return false;
            }
            return false;
        }

        private DateTime GetExpirationDateTime(DateTime loginDateTime, int amount, string measureUnit)
        {
            switch (measureUnit)
            {
                case "s": return loginDateTime.AddSeconds(amount);
                case "m": return loginDateTime.AddMinutes(amount);
                case "h": return loginDateTime.AddHours(amount);
                case "d": return loginDateTime.AddDays(amount);
                default: return DateTime.MinValue;
            }
        }

        private bool IsSessionValid(Session session, DateTime expirationDateTime)
        {
            if (session is null) return false;
            if (expirationDateTime.Equals(DateTime.MinValue)) return false;
            if (expirationDateTime < DateTime.Now) return false; //if session expired
            if (session.LogoutDateTime < DateTime.Now) return false; //if session was closed previously
            return true;
        }

        public class SessionResult<T>
        {
            public string ErrorMessage { get; set; }
            public T Value { get; set; }
        }
    }
}

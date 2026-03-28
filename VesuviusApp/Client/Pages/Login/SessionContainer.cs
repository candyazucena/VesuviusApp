using Blazored.LocalStorage;
using System;

namespace VesuviusApp.Client.Pages.Login
{
    public class SessionContainer
    {
        private string _sessionId;
        public string SessionId
        {
            get => _sessionId;
            set
            {
                _sessionId = value;
                NotifyStateChanged();
            }
        }

        private string _userId;
        public string UserId
        {
            get => _userId;
            set
            {
                _userId = value;
                NotifyStateChanged();
            }
        }

        private string _userName;
        public string UserName
        {
            get => _userName;
            set
            {
                _userName = value;
                NotifyStateChanged();
            }
        }

        private string _userPhotoURL;
        public string UserPhotoURL
        {
            get => _userPhotoURL;
            set
            {
                _userPhotoURL = value;
                NotifyStateChanged();
            }
        }

        private ILocalStorageService LocalStorage { get; }

        public event Action OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public SessionContainer(ILocalStorageService localStorage)
        {
            //LocalStorage = localStorage;
            //var Task = localStorage.GetItemAsync<string>("sessionId");
            //while (!Task.IsCompleted);
            //SessionId = Task.Result;
        }
    }
}

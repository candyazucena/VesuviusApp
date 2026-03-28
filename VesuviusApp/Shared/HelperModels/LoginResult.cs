using VesuviusApp.Shared.Models;

namespace VesuviusApp.Shared.HelperModels
{
    public class LoginResult
    {
        public string ErrorMessage { get; set; }
        public bool IsRequiredPasswordChange { get; set; }
        public Users User { get; set; }
        //public usuarios User { get; set; }

        //public LoginResult(Users User = null, string ErrorMessage = "", bool IsRequiredPasswordChange = false)
        public LoginResult(Users User = null, string ErrorMessage = "", bool IsRequiredPasswordChange = false)
        {
            this.ErrorMessage = ErrorMessage;
            this.IsRequiredPasswordChange = IsRequiredPasswordChange;
            this.User = User;
        }

    }

}

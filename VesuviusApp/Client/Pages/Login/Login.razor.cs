using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.HelperModels;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Client.Pages.Login
{
    public partial class Login
    {
        [Inject] HttpClient httpClient { get; set; }
        LoginModel userCredentials = new LoginModel();
        [Inject] NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService LocalStorage { get; set; }

        [Inject] ApiSession ApiSession { get; set; }

        bool IsLoading { get; set; }
        bool IsRequiredPasswordChange { get; set; }
        string Message { get; set; }
        string ErrorMessage { get; set; }

        private static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            IgnoreReadOnlyProperties = true,

        };

        ChangePasswordModel model = new ChangePasswordModel();

        Users user = new Users();
        //usuarios user = new usuarios();

        private InputText UsernameText { get; set; }
        public ISyncLocalStorageService SyncLocalStorage { get; }

        public Users User { get; set; }


        //protected override async Task OnInitializedAsync()
        protected override async Task OnInitializedAsync()
        {
            var user = await ApiSession.GetUser();//Valida la sesion y regresa el usuario de la sesion
            User = await LocalStorage.GetItemAsync<Users>("UserLogin");//Solo obtiene el valor del usuario en el navegador            
            if (User is not null && user is not null)//Azucena Mejia 12Oct24 Para evitar un loop en el login
            {
                if (user.Value.UserName == User.UserName)
                {
                    Console.WriteLine("User: " + User.UserName);//sessionID, userLogin
                                                                //await LocalStorage.SetItemAsync("sessionId", session.Id.ToString());
                                                                //await LocalStorage.SetItemAsync("userId", loginResult.User.Id.ToString());
                                                                //await LocalStorage.SetItemAsync("UserLogin", loginResult.User);
                                                                //validar que la sesion este activa. En el layout

                    //Console.WriteLine("Login OnInitializedAsync");
                    NavigationManager.NavigateTo("");
                }
                //await base.OnInitializedAsync();
            }
        }

        public async Task OnConfirm()
        {
            if (string.IsNullOrWhiteSpace(userCredentials.UserName)) return;
            if (string.IsNullOrWhiteSpace(userCredentials.CurrentPassword)) return;
            IsLoading = true;
            try
            {
                var response = await httpClient.PostAsJsonAsync("api/login", userCredentials);
                if (response.IsSuccessStatusCode)
                {
                    LoginResult loginResult = await response.Content.ReadFromJsonAsync<LoginResult>();
                    ErrorMessage = loginResult.ErrorMessage;
                    if (string.IsNullOrWhiteSpace(loginResult.ErrorMessage))
                    {
                        if (loginResult.IsRequiredPasswordChange)
                        {
                            IsRequiredPasswordChange = true;
                            model.UserId = loginResult.User.Id;
                            //model.UserId = loginResult.User.RowId;
                            user = loginResult.User;
                            Message = "Su contraseña ha expirado. Favor de cambiarla";
                            //StateHasChanged();
                            return;
                        }
                        Session session = new Session()
                        {
                            LoginDateTime = DateTime.Now,
                            UserId = loginResult.User.Id
                            //UserId = loginResult.User.RowId
                        };

                        var result = await httpClient.PostAsJsonAsync("odata/session", session, jsonSerializerOptions);
                        if (result.IsSuccessStatusCode)
                        {
                            session = await result.Content.ReadFromJsonAsync<Session>();
                            await LocalStorage.SetItemAsync("sessionId", session.Id.ToString());
                            await LocalStorage.SetItemAsync("userId", loginResult.User.Id.ToString());
                            await LocalStorage.SetItemAsync("UserLogin", loginResult.User);
                        }
                        NavigationManager.NavigateTo("");
                    }
                    return;
                }
                ErrorMessage = $"No se puede iniciar sesión en este momento. Error {response.StatusCode}";
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task OnChangePassword()
        {
            if (string.IsNullOrWhiteSpace(model.Password)) return;
            if (string.IsNullOrWhiteSpace(model.ConfirmedPassword)) return;
            Message = "";
            ErrorMessage = "";
            if (userCredentials.CurrentPassword.Equals(model.Password))
            {
                ErrorMessage = "La nueva contraseña debe ser diferente a la actual";
                return;
            }
            IsLoading = true;
            var newUser = user with
            {
                LastPasswordChange = DateTime.Now,
                LastChanged = DateTime.Now,
                CurrentPassword = model.Password
            };

            user.CreationDate = new DateTime(user.CreationDate.Ticks, DateTimeKind.Local);
            user.LastPasswordChange = DateTime.Now;
            user.LastChanged = DateTime.Now;
            user.CurrentPassword = LoginUtils.Sha256_hash(model.Password).ToUpperInvariant();

            //user.Ult_Cambio_Pwd = DateTime.Now;            
            //user.Password = LoginUtils.Sha256_hash(model.Password).ToUpperInvariant();




            //JsonSerializerOptions jsonSerializerOptions2 = new()
            //{
            //    PropertyNamingPolicy = null,
            //    IgnoreReadOnlyProperties = true,
            //    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            //};


            var response = await httpClient.PutAsJsonAsync($"odata/Users/{user.Id}", user, jsonSerializerOptions);
            //var response = await httpClient.PutAsJsonAsync($"odata/Users/{user.RowId}", user, jsonSerializerOptions);
            if (response.IsSuccessStatusCode)
            {
                Message = "Contraseña actualizada correctamente.";
                ErrorMessage = "";
                userCredentials.CurrentPassword = model.Password; //Actualizar las credenciales del usuario para iniciar sesión correctamente
                await OnConfirm();
                if (string.IsNullOrWhiteSpace(ErrorMessage))
                {
                    Message += " Iniciando sesión";
                    await Task.Delay(10000); //se añade espera para 
                    NavigationManager.NavigateTo("");
                }
                Message = "";
            }
            IsLoading = false;
        }
    }
    public class ChangePasswordModel
    {
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        [Compare("Password", ErrorMessage = "Las contraseñas deben coincidir")]
        public string ConfirmedPassword { get; set; }
    }
}

using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using VesuviusApp.Client.Pages.Login;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.HelperModels;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers.Identity
{
    [Route("api/[controller]")]
    public class LoginController : ODataController
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _dbContext;

        public LoginController(IConfiguration configuration, AppDbContext dbContext)
        {
            _configuration = configuration;
            _dbContext = dbContext;
        }

        //public async Task<IActionResult> Login()
        //{

        //}
        public static string sha256_hash(string value)
        {
            StringBuilder Sb = new StringBuilder();
            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }
            return Sb.ToString();
        }
        [HttpPost]
        public async Task<LoginResult> Login([FromBody] LoginModel login)
        {
            try
            {
                if (!ModelState.IsValid) return new LoginResult(ErrorMessage: "Model not valid");

                Users user = _dbContext.Users.FirstOrDefault(user => user.UserName == login.UserName && user.IsActive == true);

                if (user is null) return new LoginResult(ErrorMessage: "Usuario no encontrado");

                if (user.LastModifiedByUser is not null) user.LastModifiedByUser.LastModifiedByUser = null; //Bryan - 26/05/2021 - Null para evitar referencia cíclica que termina en loop infinito al generar el json del LoginResult

                if (user.IsBlocked) return new LoginResult(ErrorMessage: "Cuenta bloqueada. Contacte con el administrador");

                string hashedPassword = LoginUtils.Sha256_hash(login.CurrentPassword).ToUpperInvariant(); //Almacenar las contraseñas upper case

                if (user.CurrentPassword.Equals(hashedPassword))
                {
                    user.FailedLoginAttempts = 0;
                    _dbContext.Update(user);
                    await _dbContext.SaveChangesAsync();

                    int changePasswordDays = _configuration.GetValue<int>("ChangePasswordDays");
                    if (user.LastPasswordChange.AddDays(changePasswordDays) <= DateTime.Now)
                    {
                        LoginResult loginResult = new LoginResult(user, IsRequiredPasswordChange: true);
                        //Si el usuario y contraseña son correctos y si el usuario necesita cambiar su contraseña
                        return loginResult;
                    }
                    LoginResult loginResult1 = new LoginResult(user);
                    return loginResult1;
                }

                //La contraseña no es correcta. Incrementar el valor de FailedLoginAttempts
                user.FailedLoginAttempts = (short)(user.FailedLoginAttempts + 1);
                int maxPasswordAttempts = _configuration.GetValue<int>("MaxPasswordAttempts");
                string ErrorMessage = $"Usuario y/o contraseña incorrectos. Intentos restantes: {maxPasswordAttempts - user.FailedLoginAttempts}";
                if (user.FailedLoginAttempts >= maxPasswordAttempts)
                {
                    user.IsBlocked = true;
                    ErrorMessage = "Usuario y/o contraseña incorrectos. Cuenta bloqueada.";
                }
                _dbContext.Update(user);
                await _dbContext.SaveChangesAsync();
                return new LoginResult(ErrorMessage: ErrorMessage);
            }
            catch (Exception ex)
            {
                return new LoginResult(ErrorMessage: ex.ToString());
            }
        }
    }
}

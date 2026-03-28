using System.ComponentModel.DataAnnotations;

namespace VesuviusApp.Shared.HelperModels
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Ingrese su nombre de usuario")]
        [MaxLength(256)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Ingrese su contraseña")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }
    }
}

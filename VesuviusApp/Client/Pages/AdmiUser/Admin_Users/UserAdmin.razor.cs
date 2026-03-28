using ClosedXML.Excel;
using LanguageExt;
using MatBlazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VesuviusApp.Client.Pages.Login;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.HelperModels;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Client.Pages.AdmiUser.Admin_Users
{
    public partial class UserAdmin
    {
        [Inject]
        HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }
        public string contraseña { get; set; }
        public string NewPassword { get; set; }

        [Inject]
        IJSRuntime JSRuntime { get; set; }
        string Mensaje;
        MatTheme theme = new MatTheme()
        {
            Primary = "#0288d1",
            Secondary = "#0288d1"
        };

        //Users user = new Users();
        Users user = new Users();

        List<Users> UsersList = new List<Users>();
        //List<usuarios> UsersList = new List<usuarios>();

        List<Roles> roles = new List<Roles>();

        public string UserId { get; private set; }

        Roles rol = new Roles();

        MemoryStream memoryStream = new MemoryStream();
        IBrowserFile file;
        string status;

        public string DownloadURL { get; set; }
        public bool isload;

        protected override async Task OnInitializedAsync()
        {
            isload = true;
            HideLabel = true;
            showView = true;
            DownloadURL = await GetDownloadURL();
            
            var response = await HttpClient.GetFromJsonAsync<ODataApiResponse<Users>>($"odata/Users/?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {HideLabel.ToString().ToLower()}");
            UsersList = response.Value.ToList();
            var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=LastModifiedByUser&$filter=IsActive Eq true");            
            roles = response1.Value.ToList();
            var result = await ApiSession.GetUser();
            if (result.Value is not null)
            {
                UserId = result.Value.Id.ToString();
                //UserId = result.Value.RowId.ToString();
            }
            UserId = await HttpClient.GetStringAsync("api/AppSettings/UserId");
            isload = false;
            await base.OnInitializedAsync();
            StateHasChanged();
        }
        private static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            IgnoreReadOnlyProperties = true
        };

        public void SelectUser(object emp)
        {
            //var current = (Users)emp;
            var current = (Users)emp;
            if (current != null)
            {
                user = current;
            }
            else
            {
                //user = new Users();
                user = new Users();
            }
        }

        private async Task<string> GetDownloadURL()
        {
            string url = "";
            try
            {
                url = await HttpClient.GetStringAsync("api/AppSettings/UploadURL");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return url;
        }
        public async Task<string> UploadFile(MemoryStream data, string fileName)
        {
            if (data is null) return null;
            if (string.IsNullOrEmpty(fileName)) return null;
            var content = new MultipartFormDataContent
            {
                {new ByteArrayContent(data.GetBuffer()),"\"upload\"",fileName }
            };
            var result = await HttpClient.PostAsync(DownloadURL, content);
            var path = await result.Content.ReadAsStringAsync();
            return path;
        }
        async Task FilesReady(InputFileChangeEventArgs e)
        {
            file = e.File;
            if (file != null)
            {
                memoryStream = new MemoryStream();
                await file.OpenReadStream(int.MaxValue).CopyToAsync(memoryStream);

                status = $"Upload {file.Size} bytes from {file.Name}";
            }
        }
        bool dialogOpen = false;
        bool dialogMod = false;
        bool dialogRem = false;
        bool dialogPass = false;
        bool dialogBlock = false;
        void OpenPass()
        {
            dialogPass = true;
            Mensaje = "";
            NewPassword = "";
        }
        void OpenBlock()
        {
            dialogBlock = true;
            Mensaje = "";
        }
        void CloseBlock()
        {
            dialogBlock = false;
            Mensaje = "";
        }
        void ClosePass()
        {
            NewPassword = "";
            dialogPass = false;
        }
        void OpenDialog()
        {
            //user = new Users();
            user = new Users();
            dialogOpen = true;
            Mensaje = "";
            contraseña = "";
            status = null;
        }
        void OpenMod()
        {
            dialogMod = true;
            Mensaje = "";
            contraseña = "";
            status = null;
        }
        void CloseDialog()
        {
            dialogOpen = false;
        }
        void CloseMod()
        {
            dialogMod = false;
        }
        void OpenRem()
        {
            dialogRem = true;
            Mensaje = "";
        }
        void CloseRem()
        {
            dialogRem = false;
            Mensaje = "";
        }
        bool IsValidUser()
        {
            if (string.IsNullOrEmpty(user.UserName)) return false;
            if (user.Roles.Equals(Guid.Empty)) return false;
            if (string.IsNullOrEmpty(user.LastName)) return false;
            if (string.IsNullOrEmpty(user.FirstName)) return false;
            if (string.IsNullOrEmpty(user.Email)) return false;

            //if (string.IsNullOrEmpty(user.Usuario_ID)) return false;
            //if (user.Rol.Equals(Guid.Empty)) return false;           
            return true;
        }


        async Task AddUser()
        {
            if (!IsValidUser()) return;
            //sha256_hash(contraseña);
            var path = await UploadFile(memoryStream, file?.Name);
            string hashedPassword = LoginUtils.Sha256_hash(contraseña).ToUpperInvariant();
            user.CurrentPassword = hashedPassword;
            user.CreationDate = DateTime.Now;
            user.LastChanged = DateTime.Now;
            user.IsActive = true;
            user.LastModifiedBy = new Guid(UserId);
            user.PhotoURL = path;
            user.FailedLoginAttempts = 0;
            user.IsBlocked = false;
            user.LastPasswordChange = DateTime.Now;

            //user.Password = hashedPassword;            
            //user.Ult_Cambio_Pwd = DateTime.Now;            
            //user.RowId = new Guid(UserId);            
            //user.Cont_Pwd_Error = 0;
            //user.Estatus = "A";
            //user.Ult_Cambio_Pwd = DateTime.Now;
            try
            {
                var response = await HttpClient.PostAsJsonAsync($"odata/Users", user, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
                Mensaje = "Se agrego correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                Mensaje = "No se pudo agregar correctamente el registro";
            }
            file = null;
            status = null;
            await Task.Delay(2000);
            dialogOpen = false;
            await OnInitializedAsync();
            contraseña = "";
        }

        async Task ModifyUser()
        {
            if (!IsValidUser()) return;
            var path = await UploadFile(memoryStream, file?.Name);
            user.LastChanged = DateTime.Now;
            user.LastModifiedBy = new Guid(UserId);
            user.PhotoURL = path ?? user.PhotoURL;
            //user.Ult_Cambio_Pwd = DateTime.Now;
            //user.RowId = new Guid(UserId);
            try
            {
                var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=ScreenRoles&$filter=IsActive Eq true and Id Eq {user.Roles}");
                //var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=ScreenRoles&$filter=IsActive Eq true and Id Eq {user.Rol}");
                //user.Role = response1.Value.First();
                //user.Rol = response1.Value.First();
                var response2 = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.Id}", user, jsonSerializerOptions);
                //var response2 = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.RowId}", user, jsonSerializerOptions);
                response2.EnsureSuccessStatusCode();
                await OnInitializedAsync();
                Mensaje = "Se ha modificado correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                Mensaje = "No se pudo agregar correctamente el registro";
            }
            file = null;
            status = null;
            StateHasChanged();
            await Task.Delay(2000);
            dialogMod = false;
            await OnInitializedAsync();
        }
        async Task Remove()
        {
            if (!IsValidUser()) return;
            user.LastChanged = DateTime.Now;
            user.IsActive = false;
            user.LastModifiedBy = new Guid(UserId);

            //user.Ult_Cambio_Pwd = DateTime.Now;
            //user.Estatus = "A";
            //user.RowId = new Guid(UserId);

            try
            {
                var response = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.Id}", user, jsonSerializerOptions);
                //var response = await HttpClient.PutAsJsonAsync<Users>($"odata/usuarios/{user.RowId}", user, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
#pragma warning disable CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                OnInitializedAsync();
#pragma warning restore CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                Mensaje = "Se modifico correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Mensaje = "No se pudo modfificar correctamente el registro";
            }
            await OnInitializedAsync();

        }

        public static String sha256_hash(string value)
        {
            StringBuilder Sb = new StringBuilder();

            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                Byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (Byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }

        private IEnumerable<string> PasswordStrength(string pw)
        {
            if (string.IsNullOrWhiteSpace(pw))
            {
                yield return "Password is required!";
                yield break;
            }
            if (pw.Length < 8)
                yield return "La contraseña debe tener al menos una longitud de 8";
            if (!Regex.IsMatch(pw, @"[A-Z]"))
                yield return "La contraseña debe contener al menos una letra mayúscula";
            if (!Regex.IsMatch(pw, @"[a-z]"))
                yield return "La contraseña debe contener al menos una letra minúscula";
            if (!Regex.IsMatch(pw, @"[0-9]"))
                yield return "La contraseña debe contener al menos un dígito";
        }
        private string PasswordMatch(string arg)
        {
            if (contraseña.Equals(arg))
            {
                return null;
            }
            else
            {
                return "La contraseña no concuerda";
            }
        }
        private string PasswordMatchNew(string arg)
        {
            if (NewPassword.Equals(arg))
            {
                return null;
            }
            else
            {
                return "La contraseña no concuerda";
            }
        }


        async Task UpdatePassword()
        {
            if (string.IsNullOrWhiteSpace(user.UserName)) return;
            //if (string.IsNullOrWhiteSpace(user.Usuario_ID)) return;
            if (string.IsNullOrWhiteSpace(NewPassword)) return;
            string hashedPassword = LoginUtils.Sha256_hash(NewPassword).ToUpperInvariant();
            if (user.CurrentPassword.Equals(hashedPassword))
            //if (user.Password.Equals(hashedPassword))
            {
                Mensaje = "La contraseña no puede ser la misma";
            }
            else
            {
                user.LastChanged = DateTime.Now;
                user.CurrentPassword = hashedPassword;
                user.FailedLoginAttempts = 0;
                user.IsBlocked = false;
                user.LastPasswordChange = DateTime.Now;
                user.LastModifiedBy = new Guid(UserId);

                //user.Ult_Cambio_Pwd = DateTime.Now;
                //user.Password = hashedPassword;
                //user.Cont_Pwd_Error = 0;
                //user.Estatus = "A";                
                //user.RowId = new Guid(UserId);
                try
                {
                    var response = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.Id}", user, jsonSerializerOptions);
                    //var response = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.RowId}", user, jsonSerializerOptions);
                    response.EnsureSuccessStatusCode();
#pragma warning disable CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                    OnInitializedAsync();
#pragma warning restore CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                    Mensaje = "Se modifico correctamente el registro";
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception:" + ex.ToString());
                    Mensaje = "No se pudo modfificar correctamente el registro";
                }
                await OnInitializedAsync();
            }
            StateHasChanged();
            await Task.Delay(2000);
            dialogPass = false;
            await OnInitializedAsync();
            NewPassword = "";
        }

        async Task UserBlocked()
        {
            if (string.IsNullOrWhiteSpace(user.UserName)) return;
            if (user.IsBlocked.IsNull()) return;
            user.LastChanged = DateTime.Now;
            user.LastModifiedBy = new Guid(UserId);
            //if (string.IsNullOrWhiteSpace(user.Usuario_ID)) return;
            //if (user.Estatus.IsNull()) return; //Bloqueado o no bloqueado
            //user.Ult_Cambio_Pwd = DateTime.Now;
            //user.RowId = new Guid(UserId);
            try
            {
                var response = await HttpClient.PutAsJsonAsync<Users>($"odata/Users/{user.Id}", user, jsonSerializerOptions);
                //var response = await HttpClient.PutAsJsonAsync<Users>($"odata/usuarios/{user.RowId}", user, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
#pragma warning disable CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                OnInitializedAsync();
#pragma warning restore CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                Mensaje = "Se modifico correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Mensaje = "No se pudo modfificar correctamente el registro";
            }
            StateHasChanged();
            await OnInitializedAsync();
            await Task.Delay(2000);
            dialogBlock = false;
        }

        private async Task LoadData()
        {
            isload = true;
            HideLabel = true;
            showView = true;
            var response = await HttpClient.GetFromJsonAsync<ODataApiResponse<Users>>($"odata/Users/?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {HideLabel.ToString().ToLower()}");
            //var response = await HttpClient.GetFromJsonAsync<ODataApiResponse<usuarios>>($"odata/usuarios/?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {HideLabel.ToString().ToLower()}");
            UsersList = response.Value.ToList();
            //var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=LastModifiedByUser&$filter=IsActive Eq true");
            var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=LastModifiedByUser&$filter=IsActive Eq true");
            roles = response1.Value.ToList();
            isload = false;
            StateHasChanged();
        }
        public async Task DownloadExcelDocument()
        {
            using (var book = new ClosedXML.Excel.XLWorkbook())
            {
                ClosedXML.Excel.IXLWorksheet worksheet = book.AddWorksheet("Usuarios");

                worksheet.Cell(1, 1).Value = "User Name";
                worksheet.Cell(1, 2).Value = "Nombre";
                worksheet.Cell(1, 3).Value = "Apellido";
                worksheet.Cell(1, 4).Value = "Correo";
                worksheet.Cell(1, 5).Value = "Rol";
                worksheet.Cell(1, 6).Value = "Estado";
                worksheet.Cell(1, 7).Value = "Fecha Modificacion";
                worksheet.Cell(1, 8).Value = "Usuario";
                worksheet.Cell(1, 9).Value = "Foto Url";

                var cabecera = worksheet.Range("A1:I1");
                cabecera.Style.Font.SetFontSize(12).Font.SetFontColor(XLColor.Blue).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                var RangeColumn = worksheet.Columns("A:H");
                RangeColumn.Width = 25;
                RangeColumn.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                //sE AGREGO ESTE RANGO PARA LA URL -INICIO
                var RangeUrl = worksheet.Column("I");
                RangeUrl.Width = 70;
                RangeUrl.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                //-FIN
                worksheet.RangeUsed().SetAutoFilter();

                ushort index = 1;

                foreach (var u in UsersList)
                {
                    worksheet.Cell(index + 1, 1).Value = u.UserName;
                    worksheet.Cell(index + 1, 2).Value = u.FirstName;
                    worksheet.Cell(index + 1, 3).Value = u.LastName;
                    worksheet.Cell(index + 1, 4).Value = u.Email;
                    worksheet.Cell(index + 1, 5).Value = u.Role?.RoleName;
                    worksheet.Cell(index + 1, 6).Value = u.IsActive ? "Activo" : "Inactivo";
                    worksheet.Cell(index + 1, 7).Style.NumberFormat.Format = "dd/MMMM/yyyy HH:mm:ss";
                    worksheet.Cell(index + 1, 7).Value = u.LastChanged.ToString("dd/MMMM/yyyy HH:mm:ss");
                    worksheet.Cell(index + 1, 8).Value = u.LastModifiedByUser?.UserName;
                    worksheet.Cell(index + 1, 9).Value = u.PhotoURL;

                    //worksheet.Cell(index + 1, 1).Value = u.Usuario_ID;
                    ////worksheet.Cell(index + 1, 5).Value = u.Rol?.RolName;
                    //worksheet.Cell(index + 1, 7).Style.NumberFormat.Format = "dd/MMMM/yyyy HH:mm:ss";
                    //worksheet.Cell(index + 1, 7).Value = u.Ult_Cambio_Pwd.ToString("dd/MMMM/yyyy HH:mm:ss");
                    //worksheet.Cell(index + 1, 8).Value = u.Usuario_ID;
                    index++;
                }
                var range = worksheet.Range($"A1:I{index}");
                //range.Style.Border.BottomBorder = XLBorderStyleValues.Thick;

                worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                worksheet.PageSetup.AdjustTo(100);
                worksheet.PageSetup.PrintAreas.Add($"A1:I{index}");

                worksheet.PageSetup.AddHorizontalPageBreak(35);
                worksheet.PageSetup.SetRowsToRepeatAtTop(1, 1);
                worksheet.PageSetup.PageOrder = XLPageOrderValues.OverThenDown;
                worksheet.PageSetup.PagesWide = 1; //Ajustar el ancho de impresión a 1 página
                                                   //////////////

                using (var stream = new System.IO.MemoryStream())
                {
                    book.SaveAs(stream);
                    book.Dispose();
                    var content = stream.ToArray();
                    stream.Dispose();
                    var fileName = $"Usuarios_{DateTime.Now}.xlsx";
                    await JSRuntime.InvokeAsync<object>("saveFile", fileName, Convert.ToBase64String(content));

                }
            }
        }

        void SortData(MatSortChangedEvent sort)
        {
            UsersList = UsersList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<Users> comparison = null;
                //Comparison<usuarios> comparison = null;
                switch (sort.SortId)
                {
                    case "User":
                        comparison = (s1, s2) => s1.UserName.CompareTo(s2.UserName);
                        //comparison = (s1, s2) => s1.Usuario_ID.CompareTo(s2.Usuario_ID);
                        break;
                    case "Create Date":
                        comparison = (s1, s2) => s1.CreationDate.CompareTo(s2.CreationDate);
                        break;
                    case "Last":
                        comparison = (s1, s2) => s1.LastChanged.CompareTo(s2.LastChanged);
                        //comparison = (s1, s2) => s1.Ult_Cambio_Pwd.CompareTo(s2.Ult_Cambio_Pwd);
                        break;
                    case "Rol":
                        comparison = (s1, s2) => s1.Role.RoleName.CompareTo(s2.Role.RoleName);
                        comparison = (s1, s2) => s1.Role.Id.CompareTo(s2.Role.Id);
                        break;
                    case "FirstName":
                        comparison = (s1, s2) => s1.FirstName.CompareTo(s2.FirstName);
                        break;
                    case "LastName":
                        comparison = (s1, s2) => s1.LastName.CompareTo(s2.LastName);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        UsersList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        UsersList.Sort(comparison);
                    }
                }
            }
            StateHasChanged();
        }


        private bool HideLabel { get; set; } = true;


        async void FilteraAI()
        {
            //if (!IsValidAI()) return;
            isload = true;
            //Botones = true;
            //var filterAI = await HttpClient.GetFromJsonAsync<ODataApiResponse<usuarios>>($"odata/usuarios/"); //?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {HideLabel.ToString().ToLower()}");
            var filterAI = await HttpClient.GetFromJsonAsync<ODataApiResponse<Users>>($"odata/Users/?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {HideLabel.ToString().ToLower()}");
            UsersList = filterAI.Value.ToList();                                      //odata/Users/?$expand=LastModifiedByUser,Role($expand=ScreenRoles)&$filter=IsActive Eq {valueAI}true
            showView = HideLabel;
            isload = false;
            StateHasChanged();
        }
        bool showView = true;
        public string valueAI { get; set; }

        bool dialogReactive = false;
        void OpenReactivar()
        {
            if (!string.IsNullOrEmpty(user.UserName))
            //if (!string.IsNullOrEmpty(user.Usuario_ID))
            {
                dialogReactive = true;
                Mensaje = "";
            }
        }

        async Task ReactivarUser()
        {
            user.IsActive = true;
            user.LastChanged = DateTime.Now;
            user.LastModifiedBy = new Guid(UserId);

            //user.Estatus = "A";
            //user.Ult_Cambio_Pwd = DateTime.Now;
            //user.RowId = new Guid(UserId);
            try
            {
                var response = await HttpClient.PutAsJsonAsync($"odata/Users/{user.Id}", user, jsonSerializerOptions);
                //var response = await HttpClient.PutAsJsonAsync($"odata/usuarios/{user.RowId}", user, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
#pragma warning disable CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                OnInitializedAsync();
#pragma warning restore CS4014 // Como esta llamada no es 'awaited', la ejecución del método actual continuará antes de que se complete la llamada. Puede aplicar el operador 'await' al resultado de la llamada.
                Mensaje = "Se ha modificado correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                Mensaje = "No se ha modificado el registro correctamente";
            }
            StateHasChanged();
            await Task.Delay(2000);
            dialogReactive = false;
            await OnInitializedAsync();
        }
        private void CloseDialogReactive()
        {
            dialogReactive = false;
        }
    }

}
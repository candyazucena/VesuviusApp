using MatBlazor;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.HelperModels;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Client.Pages.AdmiUser.AdmiRoles
{
    public partial class RolesAdmin
    {
        [Inject]
        HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }
        public string UserId { get; set; }

        public Users CurrentUser { get; set; }
        //public usuarios CurrentUser { get; set; }

        Roles rol = new Roles();
        List<Roles> roles = new List<Roles>();

        List<Screen> screens = new List<Screen>(); //Lista de pantallas

        private HashSet<Screen> SelectedScreens = new HashSet<Screen>();//Lista de pantallas seleccionadas por el usuario

        //HashSet<Screen> SelectedScreens { get; set; }

        List<ScreenRoles> Privilegios = new List<ScreenRoles>(); //Lista de Privilegios/Permisos


        string Message;
        bool dialogOpen = false;
        bool dialogMod = false;
        bool dialogRem = false;
        private static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            IgnoreReadOnlyProperties = true
        };

        protected override async Task OnInitializedAsync()
        {
            var response = await HttpClient.GetFromJsonAsync<ODataApiResponse<Roles>>($"odata/Roles/?$expand=LastModifiedByUser,ScreenRoles($expand=Screen)&$filter=IsActive Eq true");
            roles = response.Value.ToList();
            var response1 = await HttpClient.GetFromJsonAsync<ODataApiResponse<Screen>>($"odata/Screen/?$filter=IsActive Eq true");
            screens = response1.Value.ToList();

            await base.OnInitializedAsync();//Renderiza la tabla antes 
            var result = await ApiSession.GetUser();
            if (result.Value is not null)
            {
                CurrentUser = result.Value;
                UserId = CurrentUser.Id.ToString();
                //UserId = CurrentUser.RowId.ToString();
            }
            //UserId = await HttpClient.GetStringAsync("api/AppSettings/UserId");
        }

        void OpenDialog()
        {
            rol = new Roles();
            dialogOpen = true;
            Message = "";
            SelectedScreens.Clear();
            Privilegios.Clear();
        }
        void CloseDialog()
        {
            Message = "";
            dialogOpen = false;
            SelectedScreens.Clear();
        }
        void OpenMod()
        {
            SelectedScreens.Clear();
            Privilegios.Clear();
            dialogMod = true;
            Message = "";
            ReturnScreen();
        }

        void CloseMod()
        {
            dialogMod = false;
            Message = "";
            SelectedScreens.Clear();
        }
        void OpenRem()
        {
            dialogRem = true;
            Message = "";
        }
        void CloseRem()
        {
            dialogRem = false;
            Message = "";
        }
        public void SelectRol(Object emp)
        {
            var currentRol = (Roles)emp;
            if (currentRol != null)
            {
                rol = currentRol;
            }
            else
            {
                rol = new Roles();
            }
        }
        bool IsValidRoles()
        {
            if (string.IsNullOrEmpty(rol.RoleName)) return false;
            if (string.IsNullOrEmpty(rol.RoleDescription)) return false;
            if (SelectedScreens.Count <= 0) return false;
            return true;
        }

        async Task AddRol()
        {
            if (!IsValidRoles()) return;
            rol.CreationDate = DateTime.Now;
            rol.LastChanged = DateTime.Now;
            rol.IsActive = true;
            rol.LastModifiedBy = new Guid(UserId);

            foreach (var Screen in SelectedScreens)
            {
                ScreenRoles privilegio = new ScreenRoles();

                privilegio.ScreenId = Screen.Id;
                //privilegio.Screen = Screen;
                //privilegio.CreationDate = DateTime.Now;
                //privilegio.LastChanged = DateTime.Now;


                Privilegios.Add(privilegio);



                Console.WriteLine($"Id es:{Screen.Id},Pantalla es:{Screen.ScreenName}");


            }
            rol.screenRoles = Privilegios;
            try
            {
                var response = await HttpClient.PostAsJsonAsync($"odata/Roles", rol, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
                await OnInitializedAsync();
                Message = "Se agrego correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Message = "No se pudo agregar el registro correctamente";
            }
            StateHasChanged();
            SelectedScreens.Clear();
            await OnInitializedAsync();
            await Task.Delay(2000);
            dialogOpen = false;
        }
        async Task ModifyRol()
        {
            if (!IsValidRoles()) return;
            rol.LastChanged = DateTime.Now;
            rol.LastModifiedBy = new Guid(UserId);
            //rol.LastModifiedByUser = CurrentUser;
            //delete
            try
            {
                var response = await HttpClient.DeleteAsync($"odata/ScreenRoles/{rol.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Message = "No se pudo modfificar correctamente el registro";
            }
            foreach (var Screen in SelectedScreens)
            {
                ScreenRoles privilegio = new ScreenRoles();

                privilegio.ScreenId = Screen.Id;
                //privilegio.Screen = Screen;
                //privilegio.CreationDate = DateTime.Now;
                //privilegio.LastChanged = DateTime.Now;


                Privilegios.Add(privilegio);


                Console.WriteLine($"Id es:{Screen.Id},Pantalla es:{Screen.ScreenName}");


            }
            rol.screenRoles = Privilegios;
            try
            {
                var response = await HttpClient.PutAsJsonAsync<Roles>($"odata/Roles/{rol.Id}", rol, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
                await OnInitializedAsync();
                Message = "Se modifico correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Message = "No se pudo modfificar correctamente el registro";
            }
            StateHasChanged();
            SelectedScreens.Clear();
            await Task.Delay(2000);
            dialogMod = false;
            await OnInitializedAsync();
        }

        async Task RemoveRol()
        {
            if (!IsValidRoles()) return;
            rol.LastChanged = DateTime.Now;
            rol.IsActive = false;
            rol.LastModifiedBy = new Guid(UserId);
            //rol.LastModifiedByUser = CurrentUser;
            try
            {
                var response = await HttpClient.PutAsJsonAsync<Roles>($"odata/Roles/{rol.Id}", rol, jsonSerializerOptions);
                response.EnsureSuccessStatusCode();
                await OnInitializedAsync();
                Message = "Se modifico correctamente el registro";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
                Message = "No se pudo modfificar correctamente el registro";
            }
            StateHasChanged();
            await Task.Delay(2000);
            dialogMod = false;
            await OnInitializedAsync();
        }

        MatTheme theme = new MatTheme() //Para el tema 
        {
            Primary = "#0288d1",
            Secondary = "#0288d1"
        };
        void ReturnScreen()
        {
            if (rol.screenRoles != null && rol.screenRoles.Count > 0)
            {
                foreach (var screenRegistradas in rol.screenRoles)
                {
                    Screen screen = new Screen();
                    screen.Id = screenRegistradas.ScreenId;
                    screen.ScreenName = screenRegistradas.Screen?.ScreenName;
                    screen.IsActive = screenRegistradas.Screen.IsActive;
                    screen.CreationDate = screenRegistradas.Screen.CreationDate;
                    screen.LastChanged = screenRegistradas.Screen.LastChanged;
                    screen.LastModifiedBy = screenRegistradas.Screen.LastModifiedBy;
                    screen.Module = screenRegistradas.Screen.Module;

                    SelectedScreens.Add(screen);


                }
                Console.WriteLine($"selectedscreen{SelectedScreens.Count}");
            }
            else
            {
                SelectedScreens.Clear();
            }
        }
        void SortData(MatSortChangedEvent sort)
        {
            roles = roles.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<Roles> comparison = null;
                switch (sort.SortId)
                {
                    case "Name":
                        comparison = (s1, s2) => s1.RoleName.CompareTo(s2.RoleName);
                        break;
                    case "Create Date":
                        comparison = (s1, s2) => s1.CreationDate.CompareTo(s2.CreationDate);
                        break;
                    case "Last":
                        comparison = (s1, s2) => s1.LastChanged.CompareTo(s2.LastChanged);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        roles.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        roles.Sort(comparison);
                    }
                }
            }
            StateHasChanged();
        }
    }
}

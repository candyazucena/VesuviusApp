using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Diagnostics;

namespace VesuviusApp.Server.Pages
{
    public class IISRestartModel : PageModel
    {
        public bool IsLoading { get; set; }
        //[Inject] HttpClient HttpClient { get; set; }

        //[Inject] public IWebHostEnvironment Environment { get; }

        public string Message { get; set; } = "Default";
        public void OnGet()
        {

        }

        public void OnPostButtonAsync()
        {
            Message = "Entra a OnPostAsync";
            ResetIIS();
        }

        private void ResetIIS()
        {
            try
            {
                IsLoading = true;
                string RootPath = "";
                try
                {
                    //RootPath = Environment.ContentRootPath;
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = "C:\\Users\\User\\Desktop" + "\\RestartIIS.lnk",
                        //FileName = RootPath + "\\RestartIIS.bat",
                        //FileName = "C:\\Windows\\System32" + "\\iisreset.exe",
                        //FileName = "C:\\Users\\User\\Desktop" + "\\RestartIIS.lnk",
                        //RedirectStandardOutput = true,
                        //RedirectStandardError = true,
                        Verb = "runas",
                        UseShellExecute = true,
                        WindowStyle = ProcessWindowStyle.Normal,

                        LoadUserProfile = true
                    };
                    process.StartInfo = startInfo;
                    if (process.Start())
                    {
                        //await Task.Delay(1000);
                        if (!process.HasExited)
                        {
                            process.WaitForExit();
                        }
                        //string error = process.StandardError.ReadToEnd();
                        //string result = process.StandardOutput.ReadToEnd();
                        Message = "ExitCode: " + process.ExitCode + ". FileName: " + process.StartInfo.FileName;
                        //if (error != null && error != "")
                        //    return BadRequest("Se ha producido un error al ejecutar el proceso. Error: " + error);
                        //else //Éxito
                        //    return Ok("ok" + result); //Devuelve el resultado 
                    }
                }
                catch (Exception ex)
                {
                    Message = RootPath + "\\RestartIIS.lnk " + ex.ToString();
                }
                IsLoading = false;
            }
            catch (Exception ex)
            {
                Message = ex.ToString();
            }
        }
    }
}

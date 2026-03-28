using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace VesuviusApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IISController : ODataController
    {
        public IWebHostEnvironment Environment { get; }

        public IISController(IWebHostEnvironment environment)
        {
            Environment = environment;
        }

        [HttpGet]
#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task<IActionResult> Get()
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            string RootPath = "";
            try
            {
                RootPath = Environment.ContentRootPath;
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = RootPath + "\\RestartIIS.lnk",
                    //RedirectStandardOutput = true,
                    //RedirectStandardError = true,
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Normal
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
                    return Ok(process.ExitCode);
                    //if (error != null && error != "")
                    //    return BadRequest("Se ha producido un error al ejecutar el proceso. Error: " + error);
                    //else //Éxito
                    //    return Ok("ok" + result); //Devuelve el resultado 
                }
            }
            catch (Exception ex)
            {
                return Ok(RootPath + "\\RestartIIS.lnk " + ex.ToString());
            }
            return Ok("error1");
        }
        //[HttpDelete]
        //public async Task<IActionResult> Delete()
        //{
        //    Process process = new Process();
        //    ProcessStartInfo startInfo = new ProcessStartInfo
        //    {
        //        WindowStyle = ProcessWindowStyle.Normal,
        //        FileName = "cmd.exe",
        //        Arguments = "iisreset",
        //        RedirectStandardOutput = true
        //    };
        //    process.StartInfo = startInfo;
        //    process.Start();            
        //    process.WaitForExit();
        //    var value = process.StandardOutput;
        //    return Ok(value);
        //}
        [HttpDelete]
#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task<IActionResult> Delete()
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            string RootPath = "";
            try
            {
                RootPath = Environment.ContentRootPath;
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    //FileName = RootPath + "\\RestartIIS.lnk",
                    //FileName = RootPath + "\\RestartIIS.bat",
                    FileName = "C:\\Windows\\System32" + "\\iisreset.exe",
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
                    return Ok("ExitCode: " + process.ExitCode + ". FileName: " + process.StartInfo.FileName + ". LoadUserProfile: " + process.StartInfo.LoadUserProfile);
                    //if (error != null && error != "")
                    //    return BadRequest("Se ha producido un error al ejecutar el proceso. Error: " + error);
                    //else //Éxito
                    //    return Ok("ok" + result); //Devuelve el resultado 
                }
            }
            catch (Exception ex)
            {
                return Ok(RootPath + "\\RestartIIS.lnk " + ex.ToString());
            }
            return Ok("error1");
        }
    }
}

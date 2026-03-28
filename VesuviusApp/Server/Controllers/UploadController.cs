using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace VesuviusApp.Server.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class UploadController : Controller
    {
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public UploadController(IWebHostEnvironment environment, IConfiguration config)
        {
            this.environment = environment;
            this.configuration = config;
        }
        [DisableRequestSizeLimit]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 2147483647)]
        [RequestSizeLimit(2147483647)]
        public async Task<string> Post()
        {
            if (HttpContext.Request.Form.Files.Any())
            {
                //var ruta = "C:\\Users\\tsi-s\\Pictures\\external";
                //var ruta = "C:\\Users\\User\\Pictures\\external";
                //var ruta = "\\\\MXMO-DT72MPCP2\\Users\\repack\\Pictures\\external\\test";
                var ruta = configuration.GetValue<string>("FolderRoute");
                //var ruta1 = "http://localhost:80/external";
                string path = "";
                foreach (var file in HttpContext.Request.Form.Files)
                {
                    path = Path.Combine(ruta, file.FileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
                return path;
            }
            return string.Empty;
        }

        //Endpoint para obtener la imagen de una ruta física (se requiere que ambos directorios tengan las mismas imágenes) (Se usa si se puede copiar las imágenes de una estación a la otra)
        [HttpGet("image/{url}")]
        public IActionResult GetImages(string url) //url tiene _ como caracter separador de ruta
        {
            url = url.Replace("__", "/");
            var folderPath = Path.Combine(url);

            var file = System.IO.File.ReadAllBytes(folderPath);

            return File(file, "image/jpg");
        }
        [HttpGet("video/{url}")]
        public IActionResult GetVideo(string url) //url tiene _ como caracter separador de ruta
        {
            url = url.Replace("__", "/");
            var folderPath = Path.Combine(url);

            var file = System.IO.File.ReadAllBytes(folderPath);

            return File(file, "video/mp4");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;

namespace VesuviusApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppSettingsController : ControllerBase
    {
        private readonly IConfiguration configuration;

        public AppSettingsController(IConfiguration config)
        {
            configuration = config;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var value = "";
            try
            {
                value = configuration.GetValue<string>("StationName").ToString();
            }
            catch (Exception ex)
            {
                value = ex.ToString();
                return BadRequest(value);
            }
            return Ok(value);
        }
        //[HttpGet("UserId")]
        //public IActionResult GetUserId()
        //{
        //    var value = "";
        //    try
        //    {
        //        value = configuration.GetValue<string>("UserId").ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        value = ex.ToString();
        //        return BadRequest(value);
        //    }
        //    return Ok(value);
        //}

        [HttpGet("{key}")]
        public IActionResult GetValue(string key)
        {
            var value = "";
            try
            {
                value = configuration.GetValue<string>(key).ToString();
            }
            catch (Exception ex)
            {
                value = ex.ToString();
                return BadRequest(value);
            }
            return Ok(value);
        }
    }
}

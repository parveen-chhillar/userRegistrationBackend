using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using UserRegistrationAPI.BusinessLogic;

namespace UserRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection");
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();


        [HttpGet]
        [Route("GetCityList")]
        public async Task<ActionResult> GetCityeList()
        {
            try
            {
                City ct = new City(_connectionString);
                var list = await ct.GetAllCityListAsync();
                return (list != null
                   ? StatusCode(StatusCodes.Status200OK, list)
                   : StatusCode(StatusCodes.Status400BadRequest, "No data found. Try again or check logs."));
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Server error. Please try again.");
            }
        }

        [HttpGet]
        [Route("GetCityListByStateId")]
        public async Task<ActionResult> GetCityeListBySateId(int id)
        {
            try
            {
                City ct = new City(_connectionString);
                var list = ct.GetAllCityListByStateIdAsync(id);
                return (list != null
                   ? StatusCode(StatusCodes.Status200OK, list)
                   : StatusCode(StatusCodes.Status400BadRequest, "No data found. Try again or check logs."));
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Server error. Please try again.");
            }
        }
    }
}

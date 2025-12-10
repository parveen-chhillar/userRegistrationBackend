using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserRegistrationAPI.BusinessLogic;

namespace UserRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatesController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection");
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        [HttpGet]
        [Route("GetStateList")]
        public async Task<ActionResult> GetStateList()
        {
            try
            {
                State st = new State(_connectionString);
                var list = await st.GetAllStateListAsync();
                return (list != null
                   ? StatusCode(StatusCodes.Status200OK, list)
                   : StatusCode(StatusCodes.Status400BadRequest, "No data found. Try again or check logs."));
            }
            catch (Exception ex) { 
                Logger.Error(ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Server error. Please try again.");
            }
        }
    }
}

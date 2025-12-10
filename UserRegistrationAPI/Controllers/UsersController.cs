using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using UserRegistrationAPI.BusinessLogic;
using UserRegistrationAPI.DTOs;

namespace UserRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IConfiguration configuration) : ControllerBase
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection");

      
        [HttpPost]
        [Consumes("multipart/form-data")]
        [Route("InsertUser")]
        public async Task<ActionResult> InsertUser([FromForm] UserFormDto userForm)
        {
            try
            {
                List<string> selectedHobbies = new List<string>();
                if (!string.IsNullOrEmpty(Request.Form["hobbies"]))
                {
                    selectedHobbies = JsonSerializer.Deserialize<List<string>>(Request.Form["hobbies"]);
                }
                // Convert UserFormDto to your internal UserDto
                var user = new UserDto
                {
                    Name = userForm.Name,
                    Gender = userForm.Gender,
                    Dob = userForm.Dob,
                    Email = userForm.Email,
                    Mobile = userForm.Mobile,
                    Phone = userForm.Phone,
                    State = userForm.State,
                    City = userForm.City,
                    Hobbies = selectedHobbies,
                    Agree = userForm.Agree,
                    PhotoPath = null
                };

                // Save photo if exists
                if (userForm.Photo != null && userForm.Photo.Length > 0)
                {
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "Upload");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string uniqueFileName = Guid.NewGuid() + System.IO.Path.GetExtension(userForm.Photo.FileName);
                    string fullPath = Path.Combine(uploadFolder, uniqueFileName);

                    using (var fs = new FileStream(fullPath, FileMode.Create))
                        await userForm.Photo.CopyToAsync(fs);

                    user.PhotoPath = Path.Combine("Upload", uniqueFileName).Replace("\\", "/");
                }

                // Call your business logic
                User _user = new User(_connectionString);
                string result = await _user.InsertUser(user);

                if (result == "Success")
                    return Ok(new { message = "User inserted successfully", photo = user.PhotoPath });
                else
                    return BadRequest(new { message = "Failed to insert user" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetAllUserList")]
        public async Task<ActionResult> GetAllUserList()
        {
            try
            {
                User _user = new User(_connectionString);
                var list = await _user.GetAllUsersAsync();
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

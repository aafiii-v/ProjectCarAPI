using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DTO;
using ProjectCarAPI.Services;

namespace ProjectCarAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // POST: api/User/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRequestDTO request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = "Bad Request",
                    Data = "Username, password, dan nama wajib diisi."
                });
            }

            try
            {
                var user = await _userService.Register(request);

                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                return Conflict(new GeneralResponse
                {
                    StatusCode = "409",
                    StatusDesc = "Conflict",
                    Data = ex.Message
                });
            }
        }

        // POST: api/User/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = "Bad Request",
                    Data = "Username dan password wajib diisi."
                });
            }

            try
            {
                // Mengubah service agar mengembalikan UserDTO
                var userDto = await _userService.Login(request.UserName, request.PasswordHash);

                if (userDto == null)
                {
                    return Unauthorized(new GeneralResponse
                    {
                        StatusCode = "401",
                        StatusDesc = "Unauthorized",
                        Data = "Username atau password salah."
                    });
                }

                // Login berhasil, kirim data user lengkap
                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = userDto // Berisi Id, SetToken, dan info user lainnya
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Internal Server Error",
                    Data = ex.Message
                });
            }
        }

        // GET: api/User/get-all
        [HttpGet("GetAllUser")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var role = Request.Headers["Role"].ToString();
                var users = await _userService.GetAllUsers(role);

                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = users
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Failed",
                    Data = ex.Message
                });
            }
        }

        // GET: api/User/get/{id}
        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound(new GeneralResponse
                    {
                        StatusCode = "404",
                        StatusDesc = "Not Found",
                        Data = $"User dengan Id {id} tidak ditemukan."
                    });
                }

                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Failed",
                    Data = ex.Message
                });
            }
        }

        // PUT: api/User/update/{id}
        [HttpPut("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateRequestDTO update)
        {
            try
            {
                bool result = await _userService.UpdateUser(id, update);

                if (!result)
                {
                    return NotFound(new GeneralResponse
                    {
                        StatusCode = "404",
                        StatusDesc = "User not found",
                        Data = null
                    });
                }

                var updatedUser = await _userService.GetUserById(id);

                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "User updated successfully",
                    Data = updatedUser
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = "Failed",
                    Data = ex.Message
                });
            }
        }

        // DELETE: api/User/delete/{id}
        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUser(id);

                if (!result)
                {
                    return NotFound(new GeneralResponse
                    {
                        StatusCode = "404",
                        StatusDesc = "Not Found",
                        Data = $"User dengan Id {id} tidak ditemukan."
                    });
                }

                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = $"User dengan Id {id} berhasil dihapus."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Internal Server Error",
                    Data = ex.Message
                });
            }
        }



    }
}

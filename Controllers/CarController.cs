using Microsoft.AspNetCore.Mvc;
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DTO;
using ProjectCarAPI.Services;

namespace ProjectCarAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : Controller
    {
        private readonly CarService _carService;

        public CarController(CarService carService)
        {
            _carService = carService;
        }

        [HttpGet("GetListCar")]
        public IActionResult Get()
        {
            try
            {
                var Carlist = _carService.GetListCar();
                var Response = new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = Carlist
                };
                return Ok(Response);
            }
            catch (Exception ex)
            {
                var Response = new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Failed",
                    Data = ex.Message
                };
                return BadRequest(Response);
            }
        }

        [HttpGet]
        [Route("GetCarById/{Id}")]
        public IActionResult GetCarById(int Id)
        {
            try
            {
                var carById = _carService.GetCarById(Id);
                var Response = new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = carById
                };
                return Ok(Response);
            }
            catch (Exception ex)
            {
                var Response = new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Failed",
                    Data = ex.Message
                };
                return BadRequest(Response);
            }
        }

        [HttpPost("AddCar")]
        public async Task<IActionResult> AddCar([FromBody] CarRequestDTO addCar)
        {
            try
            {
                var result = await _carService.AddCar(addCar);
                if (result)
                {
                    var Response = new GeneralResponse
                    {
                        StatusCode = "200",
                        StatusDesc = "Success",
                        Data = "Car added successfully"
                    };
                    return Ok(Response);
                }
                else
                {
                    var Response = new GeneralResponse
                    {
                        StatusCode = "500",
                        StatusDesc = "Failed",
                        Data = "Failed to add car"
                    };
                    return BadRequest(Response);
                }
            }
            catch (Exception ex)
            {
                var Response = new GeneralResponse
                {
                    StatusCode = "500",
                    StatusDesc = "Failed",
                    Data = ex.Message
                };
                return BadRequest(Response);
            }
        }

        [HttpPut("UpdateCar/{id}")]
        public async Task<IActionResult> UpdateCar(int id, [FromBody] CarRequestDTO updateCar)
        {
            try
            {
                var result = await _carService.UpdateCar(id, updateCar);
                if (result)
                {
                    return Ok(new GeneralResponse
                    {
                        StatusCode = "200",
                        StatusDesc = "Success",
                        Data = "Car updated successfully"
                    });
                }
                else
                {
                    return BadRequest(new GeneralResponse
                    {
                        StatusCode = "400",
                        StatusDesc = "Failed",
                        Data = "Failed to update car"
                    });
                }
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

        [HttpDelete("DeleteCar/{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            try
            {
                var result = await _carService.DeleteCar(id);
                if (result)
                {
                    return Ok(new GeneralResponse
                    {
                        StatusCode = "200",
                        StatusDesc = "Success",
                        Data = "Car deleted successfully"
                    });
                }
                else
                {
                    return BadRequest(new GeneralResponse
                    {
                        StatusCode = "400",
                        StatusDesc = "Failed",
                        Data = "Failed to delete car"
                    });
                }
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
    }
}
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DB;
using ProjectCarAPI.Model.DTO;

namespace ProjectCarAPI.Services
{
    public class CarService
    {
        private readonly ApplicationContext _context;

        public CarService(ApplicationContext context)
        {
            _context = context;
        }

        public List<CarDTO> GetListCar()
        {
            var carsData = _context.Cars.Select(car => new CarDTO
            {
                Id = car.Id.ToString(),
                Brand = car.Brand,
                Name = car.Name,
                Type = car.Type,
                Year = car.Year.ToString(),
                RentalPricePerDay = string.Format("Rp {0:N0}", car.RentalPricePerDay),
                IsAvailable = car.IsAvailable ? "Available" : "Not Available",
                ImageUrl = car.ImageUrl,
            }).ToList();
            return carsData;
        }

        public CarDTO GetCarById (int carId)
        {
            var carById = _context.Cars.Where(car => car.Id == carId).Select(car => new CarDTO
            {
                Id = car.Id.ToString(),
                Brand = car.Brand,
                Name = car.Name,
                Type = car.Type,
                Year = car.Year.ToString(),
                RentalPricePerDay = string.Format("Rp {0:N0}", car.RentalPricePerDay),
                IsAvailable = car.IsAvailable ? "Available" : "Not Available",
                ImageUrl = car.ImageUrl,
            }).FirstOrDefault();
            return carById;
        }

        public async Task<bool> AddCar(CarRequestDTO addCar)
        {
            try
            {
                var insertDataCar = new Car
                {
                    Brand = addCar.Brand,
                    Name = addCar.Name,
                    Type = addCar.Type,
                    Year = int.Parse(addCar.Year),
                    RentalPricePerDay = decimal.Parse(addCar.RentalPricePerDay),
                    IsAvailable = true,
                    ImageUrl = addCar.ImageUrl,
                };
                _context.Cars.Add(insertDataCar);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateCar(int Id, CarRequestDTO updateCar)
        {
            try
            {
                var getCar = _context.Cars.FirstOrDefault(car => car.Id == Id);
                if (getCar == null)
                {
                    return false;
                }
                getCar.Brand = updateCar.Brand;
                getCar.Name = updateCar.Name;
                getCar.Type = updateCar.Type;
                getCar.Year = int.Parse(updateCar.Year);
                getCar.RentalPricePerDay = decimal.Parse(updateCar.RentalPricePerDay);
                getCar.ImageUrl = updateCar.ImageUrl;
                _context.Cars.Update(getCar);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteCar(int Id)
        {
            try
            {
                var getCar = _context.Cars.FirstOrDefault(car => car.Id == Id);
                if (getCar == null)
                {
                    return false;
                }
                _context.Cars.Remove(getCar);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}
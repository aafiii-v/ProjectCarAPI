using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProjectCarAPI.Helper;
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DB;
using ProjectCarAPI.Model.DTO;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectCarAPI.Services
{
    public class UserService
    {
        private readonly ApplicationContext _context;
        private readonly string _pepper;
        private readonly int _iteration;

        public UserService(ApplicationContext context, IConfiguration config)
        {
            _context = context;
            _pepper = config.GetSection("Security:Pepper").Value ?? "";
            _iteration = Convert.ToInt32(config.GetSection("Security:Iteration").Value ?? "100");
        }

        // Register user
        public async Task<UserDTO> Register(UserRequestDTO request)
        {
            // Cek username sudah ada
            if (await _context.Users.AnyAsync(u => u.UserName == request.UserName))
                throw new Exception("Username already exists");

            // Hash password + generate salt
            var salt = Hasher.GenerateSalt();
            var hash = Hasher.ComputeHash(request.PasswordHash, salt, _pepper, _iteration);

            // Buat token random untuk SetToken
            var token = Guid.NewGuid().ToString();

            // Buat user baru
            var user = new User
            {
                Name = request.Name,
                UserName = request.UserName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = hash,
                Salt = salt,
                Role = request.Role ?? "User", // default User jika tidak diisi
                SetToken = token
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Mapping ke DTO untuk response
            var userDto = new UserDTO
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                SetToken = user.SetToken
            };

            return userDto;
        }


        // Login user
        public async Task<UserDTO> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null)
                return null; // user tidak ditemukan

            var hash = Hasher.ComputeHash(password, user.Salt, _pepper, _iteration);
            if (hash != user.PasswordHash)
                return null; // password salah

            // Login berhasil
            return new UserDTO
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                SetToken = user.SetToken
            };
        }


        public async Task<bool> UpdateUser(int id, UserUpdateRequestDTO update)
        {
            // Cari user berdasarkan Id
            var dataUserOld = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (dataUserOld == null)
                return false;

            // Update Name
            if (!string.IsNullOrEmpty(update.Name))
                dataUserOld.Name = update.Name;

            // Update UserName dengan cek duplikat
            if (!string.IsNullOrEmpty(update.UserName))
            {
                bool usernameExists = await _context.Users
                    .AnyAsync(u => u.UserName == update.UserName && u.Id != id);
                if (usernameExists)
                    throw new Exception("Username already exists");
                dataUserOld.UserName = update.UserName;
            }

            // Update Email dengan cek duplikat
            if (!string.IsNullOrEmpty(update.Email))
            {
                bool emailExists = await _context.Users
                    .AnyAsync(u => u.Email == update.Email && u.Id != id);
                if (emailExists)
                    throw new Exception("Email already exists");
                dataUserOld.Email = update.Email;
            }

            // Update PhoneNumber
            if (!string.IsNullOrEmpty(update.PhoneNumber))
                dataUserOld.PhoneNumber = update.PhoneNumber;

            // Update Password jika ada
            if (!string.IsNullOrEmpty(update.PasswordHash))
            {
                var newSalt = Hasher.GenerateSalt();
                dataUserOld.Salt = newSalt;
                dataUserOld.PasswordHash = Hasher.ComputeHash(update.PasswordHash, newSalt, _pepper, _iteration);
            }

            // Simpan perubahan
            await _context.SaveChangesAsync();

            return true;
        }

        // Get all users with role check
        public async Task<List<UserDTO>> GetAllUsers(string requesterRole)
        {
            var users = await _context.Users.ToListAsync();
            return users.Select(u => new UserDTO
            {
                Id = u.Id.ToString(),
                Name = u.Name,
                UserName = u.UserName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                SetToken = u.SetToken
            }).ToList();
        }

        // Get user by Id
        public async Task<UserDTO> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return null;

            return new UserDTO
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            };
        }

        // Delete user by Id
        public async Task<bool> DeleteUser(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}

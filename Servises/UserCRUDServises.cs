using Microsoft.AspNetCore.Identity;
using Project1.Models;
using BCrypt.Net;

namespace Project1.Services
{
    public interface IUserService
    {
        Task<UsersModel> Register(UsersModel user);
        Task<UsersModel?> Authenticate(string username, string password);
    }
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UsersModel>> GetAllUsers()
        {
            return await _userRepository.GetAllUsers();
        }

        //public async Task<UsersModel> CreateUser(UsersModel model)
        //{
        //    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
        //    model.PasswordHash = hashedPassword;
        //    var users = new UsersModel
        //    {
        //        UserName = model.UserName,
        //        PasswordHash = model.PasswordHash,
        //        RoleId = model.RoleId,
        //    };
        //    var createdUsers = await _userRepository.CreateUser(users);
        //    var result = new UsersModel()
        //    {

        //        UserName = createdUsers.UserName,
        //        PasswordHash = createdUsers.PasswordHash,
        //        RoleId = createdUsers.RoleId,
        //    };
        //    return result;
        //}

        public async Task<UsersModel> UpdateUser(int id, UsersModel model)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
            model.PasswordHash = hashedPassword;
            var users = new UsersModel
            {
               UserName = model.UserName,
               PasswordHash = model.PasswordHash,
               RoleId = model.RoleId,
            };
            var updadedUsers = await _userRepository.UpdateUser(id, users);
            var result = new UsersModel
            {
                UserName = updadedUsers.UserName,
                PasswordHash=updadedUsers.PasswordHash,
                RoleId = updadedUsers.RoleId,
            };
            return result;
        }

        public async Task<UsersModel?> GetUserById(int id)
        {
           return await _userRepository.GetById(id);
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _userRepository.GetById(id);
            if (user == null)
                return false;

            await _userRepository.DeleteUser(id);
            return true;

        }

        public async Task<UsersModel> Register(UsersModel user)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            return await _userRepository.CreateUser(user);
        }

        public async Task<UsersModel?> Authenticate(string username, string password)
        {
            var existingUser = await _userRepository.GetByUsername(username);
            if (existingUser == null) return null;

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, existingUser.PasswordHash);
            if (!isValidPassword) return null;

            return existingUser;
        }
    }
}
using FirstDotNetApi.DTOs;
using FirstdotNetApi.Models;

namespace FirstDotNetApi.Services
{
    public interface IUserService
    {
        List<User> GetAll();
        User? GetById(int id);
        User Create (CreateUserDto dto);
        User? Update (int id, UpdateUserDto dto);
        bool Delete (int id);
    }
}


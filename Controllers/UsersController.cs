using Microsoft.AspNetCore.Mvc;
using FirstdotNetApi.Models;
using FirstDotNetApi.DTOs;

namespace FirstDotNetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new();

        // GET: api/users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(users);
        }

        // GET: api/users/1
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound($"User with id {id} not found");

            return Ok(user);
        }

        // POST: api/users
       [HttpPost]
public IActionResult CreateUser(CreateUserDto dto)
{
    var user = new User
    {
        Id = users.Count + 1,
        Name = dto.Name,
        Email = dto.Email,
        Age = dto.Age
    };

    users.Add(user);

    return CreatedAtAction(nameof(GetUserById),
        new { id = user.Id }, user);
}


        // PUT: api/users/1
        [HttpPut("{id}")]
public IActionResult UpdateUser(int id, UpdateUserDto dto)
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
        return NotFound($"User with id {id} not found");

    user.Name = dto.Name;
    user.Email = dto.Email;
    user.Age = dto.Age;

    return Ok(user);
}


        // DELETE: api/users/1
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound($"User with id {id} not found");

            users.Remove(user);
            return NoContent();
        }
    }
}

using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> _users = new List<User>();

    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(_users);
    }

    [HttpGet("/{id}")]
    public IActionResult GetUser(int id)
    {
        if (id < 0 || id >= _users.Count)
        {
            return BadRequest("Invalid ID range.");
        }
        return Ok(_users[id]);
    }

    [HttpPost]
    public IActionResult PostUser(User user)
    {
        user.CreatedAt = DateTime.Now.Date;
        user.UpdatedAt = DateTime.Now.Date;
        _users.Add(user);
        return Ok("User Successfully Created");
    }

    [HttpDelete("{id}/delete")]
    public IActionResult DeleteUser(int id)
    {
        if (id < 0 || id >= _users.Count)
        {
            return NotFound("User Not Found");
        }
        _users.RemoveAt(id);
        return Ok("User Deleted");
    }
}
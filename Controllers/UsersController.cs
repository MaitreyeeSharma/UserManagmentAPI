using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(UserStore store) : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers() => Ok(store.All());

    [HttpGet("{id:int}")]
    public IActionResult GetUser(int id) => store.Find(id) is { } user ? Ok(user) : NotFound();

    [HttpPost]
    public IActionResult CreateUser(UserRequest request)
    {
        var user = store.Create(request);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, UserRequest request) =>
        store.Update(id, request) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id) => store.Delete(id) ? NoContent() : NotFound();
}

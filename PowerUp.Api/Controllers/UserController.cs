using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PowerUp.Application.Services.Users;
using PowerUp.Domain.Abstarctions.Repositories;
using PowerUp.Domain.Requests.Users;

namespace PowerUp.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }
    
    [HttpGet] 
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] UserRequest request, CancellationToken cancellationToken)
    {
        var response = await _userService.GetAll(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await _userService.GetById(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id}")] 
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await _userService.Update(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _userService.Delete(id, cancellationToken);
        return NoContent();
    }
}
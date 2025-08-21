using Microsoft.AspNetCore.Mvc;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.Users.Models;

namespace MicroCreditPlatform.API.Controllers;

[Route("api/[controller]")]
public class UsersController : ApiController
{
    private readonly IUserService _userService;
    
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }
    
    [HttpPost("register")]
    public async Task<ActionResult<UserRegistrationResponse>> RegisterUser([FromBody] UserRegistrationRequest request)
    {
        var result = await _userService.RegisterUserAsync(request);
        
        return result.Match(
            Ok,
            Problem
        );
    }
}

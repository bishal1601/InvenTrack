using System.Security.Claims;
using InvenTrack.Dto;
using InvenTrack.Models;
using InvenTrack.Repo.Interfaces;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;

    public AccountController(IUserService userService, IRoleService roleService)
    {
        _userService = userService;
        _roleService = roleService;
    }

    // GET
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> CreateUser()
    {
        var vm = new UserVm();

        vm.Roles = await _roleService.GetRolesForDropdownAsync();// Assuming this method returns a Task<List<SelectListItem>>
        
        return View(vm);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateUser(UserVm vm)
    {
        try
        {
            if (!ModelState.IsValid) return View(vm);
            var dto = new UserDto
            {
                Username = vm.Username,
                FullName = vm.FullName,
                Email = vm.Email,
                Password = vm.Password,
                IsActive = vm.IsActive,
                RoleId = vm.RoleId,
            };
            var user = await _userService.CreateUserAsync(dto);
            return RedirectToAction("Index");
        }
        catch(Exception ex)
        {
            // Log the exception (not implemented here)
            return BadRequest(new { message = "An error occurred while creating the user." });
        }
        
    }
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userService.LoginUserAsync(vm.Username, vm.Password);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(vm);
        }

        // Sign in the user
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, user.Role?.Name ?? "User")
        };

        var identity = new ClaimsIdentity(claims, "Login");
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync("MyCookieAuth", principal);

        return RedirectToAction("Index", "Home");
    }
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
    public async Task<IActionResult> DefultUser()
    {
        try
        {
            var user = await _userService.IsUsernameAvailableAsync();
            if (user)
            {
                return RedirectToAction("Login");
            }

            
            
            var roleDto = new RoleDto
            {
                
                Name = "Admin",
                Description = "Administrator role",
                IsActive = true,
                CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                CreatedAt = DateTime.UtcNow,

            };
            var role = await _roleService.CreateRoleAsync(roleDto);
            var userDto = new UserDto
            {
                Username = "admin",
                FullName = "System Administrator",
                CreatedAt = DateTime.UtcNow,
                Email = "admin@gmail.com",
                Password = "admin123", // This should be hashed in the service
                IsActive = true,
                RoleId = role.Id,
                CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            };
            var userCreated = await _userService.CreateDefultUser(userDto);
            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return BadRequest(new { message = "An error occurred while creating the default user." });
        }
    }
    
}
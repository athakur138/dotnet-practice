using AutoMapper;
using Ecommerce_DBFirst.Interfaces;
using Ecommerce_DBFirst.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommerce_DBFirst.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin/users")]
    public class UserManagementController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(IUserService userService, IMapper mapper, ILogger<UserManagementController> logger)
        {
            _userService = userService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            ViewBag.Title = "User Management";
            var users = await _userService.GetAllUsersAsync();
            var userVms = _mapper.Map<List<UserListItemVM>>(users);
            return View(userVms);
        }

        [HttpGet("add")]
        public async Task<IActionResult> Create()
        {
            await PopulateRolesDropdown();
            return View(new UserCreateVM());
        }

        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state when creating user.");
                await PopulateRolesDropdown(model.RoleId);
                return View(model);
            }

            var (success, error) = await _userService.CreateUserAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error ?? "Unable to create user.");
                await PopulateRolesDropdown(model.RoleId);
                return View(model);
            }

            TempData["SuccessMessage"] = "User created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("Edit user requested for missing UserId: {UserId}", id);
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new UserEditVM
            {
                UserId = user.UserId,
                Username = user.Username,
                DisplayName = user.DisplayName,
                RoleId = user.RoleId,
                IsActive = user.IsActive
            };

            await PopulateRolesDropdown(user.RoleId);
            return View(model);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserEditVM model)
        {
            if (id != model.UserId)
            {
                _logger.LogWarning("Edit user id mismatch. RouteId: {RouteId}, ModelId: {ModelId}", id, model.UserId);
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state when updating UserId: {UserId}", id);
                await PopulateRolesDropdown(model.RoleId);
                return View(model);
            }

            var (success, error) = await _userService.UpdateUserAsync(model);
            if (!success)
            {
                TempData["ErrorMessage"] = error ?? "Unable to update user.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "User updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("Delete user requested for missing UserId: {UserId}", id);
                return NotFound();
            }

            var model = _mapper.Map<UserListItemVM>(user);
            return View(model);
        }

        [HttpPost("delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _userService.DeleteUserAsync(id, User.Identity?.Name);
            if (!success)
            {
                _logger.LogWarning("Delete user blocked. UserId: {UserId}, Reason: {Reason}", id, error);
                TempData["ErrorMessage"] = error ?? "Unable to delete user.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "User deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("toggle-status/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var (success, error) = await _userService.SetActiveStatusAsync(id, isActive, User.Identity?.Name);
            if (!success)
            {
                _logger.LogWarning("Toggle status blocked. UserId: {UserId}, Reason: {Reason}", id, error);
                TempData["ErrorMessage"] = error ?? "Unable to update user status.";
            }
            else
            {
                TempData["SuccessMessage"] = isActive ? "User enabled successfully!" : "User disabled successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("reset-password/{id:int}")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("Reset password requested for missing UserId: {UserId}", id);
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(new ResetPasswordVM { UserId = user.UserId, Username = user.Username });
        }

        [HttpPost("reset-password/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordVM model)
        {
            if (id != model.UserId)
            {
                _logger.LogWarning("Reset password id mismatch. RouteId: {RouteId}, ModelId: {ModelId}", id, model.UserId);
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state when resetting password for UserId: {UserId}", id);
                return View(model);
            }

            var (success, error) = await _userService.ResetPasswordAsync(model);
            if (!success)
            {
                TempData["ErrorMessage"] = error ?? "Unable to reset password.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Password reset successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateRolesDropdown(int? selectedRoleId = null)
        {
            var roles = await _userService.GetRolesAsync();
            ViewBag.RoleId = new SelectList(roles, "RoleId", "RoleName", selectedRoleId);
        }
    }
}

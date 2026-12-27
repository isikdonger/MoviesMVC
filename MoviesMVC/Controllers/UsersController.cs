#nullable disable
using APP.Domain;
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MoviesMVC.Controllers
{
    // Admins can manage all users, other users can only manage their own accounts.
    [Authorize]
    public class UsersController : Controller
    {
        // Service injections:
        private readonly IService<UserRequest, UserResponse> _userService;
        private readonly IService<RoleRequest, RoleResponse> _roleService;

        public UsersController(IService<UserRequest, UserResponse> userService,
            IService<RoleRequest, RoleResponse> roleService)
        {
            _userService = userService;
            _roleService = roleService;
        }

        // Id claim is added to the authentication cookie in CookieAuthService.
        private string AuthenticatedUserId
            => User.Claims.SingleOrDefault(claim => claim.Type == "Id")?.Value;

        private bool IsOwnAccount(int id) => id.ToString() == AuthenticatedUserId;

        private bool IsAuthorizedFor(int id) => IsOwnAccount(id) || User.IsInRole(RoleNames.Admin);

        private IActionResult RedirectToOwnAccount()
        {
            SetTempData("You are not authorized for this operation!");
            return RedirectToAction(nameof(Details), new { id = AuthenticatedUserId });
        }

        private void SetViewData()
        {
            ViewBag.RoleIds = new MultiSelectList(_roleService.List(), "Id", "Name");
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Users
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Index()
        {
            var list = _userService.List();
            return View(list);
        }

        // GET: Users/Details/5
        public IActionResult Details(int id)
        {
            if (!IsAuthorizedFor(id))
                return RedirectToOwnAccount();

            var item = _userService.Single(id);
            return View(item);
        }

        // GET: Users/Create
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Create()
        {
            SetViewData();
            return View(new UserRequest()); // for IsActive to be checked by default
        }

        // POST: Users/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Create(UserRequest user)
        {
            if (ModelState.IsValid)
            {
                var response = _userService.Add(user);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details), new { id = response.Id });
                }
                ModelState.AddModelError("", response.Message);
            }
            SetViewData();
            return View(user);
        }

        // GET: Users/Edit/5
        public IActionResult Edit(int id)
        {
            if (!IsAuthorizedFor(id))
                return RedirectToOwnAccount();

            var item = _userService.Edit(id);
            SetViewData();
            return View(item);
        }

        // POST: Users/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(UserRequest user)
        {
            if (!IsAuthorizedFor(user.Id))
                return RedirectToOwnAccount();

            if (!User.IsInRole(RoleNames.Admin))
            {
                // Only admins can change these values. They are not in the form of the
                // other users, but may still be sent in the request, therefore
                // the current values in the database are always used.
                var current = _userService.Edit(user.Id);
                user.IsActive = current?.IsActive ?? false;
                user.RoleIds = current?.RoleIds ?? new List<int>();
                ModelState.Remove(nameof(UserRequest.IsActive));
                ModelState.Remove(nameof(UserRequest.RoleIds));
            }

            if (ModelState.IsValid)
            {
                var response = _userService.Update(user);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details), new { id = response.Id });
                }
                ModelState.AddModelError("", response.Message);
            }
            SetViewData();
            return View(user);
        }

        // GET: Users/Delete/5
        public IActionResult Delete(int id)
        {
            if (!IsAuthorizedFor(id))
                return RedirectToOwnAccount();

            var item = _userService.Single(id);
            return View(item);
        }

        // POST: Users/Delete
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAuthorizedFor(id))
                return RedirectToOwnAccount();

            var response = _userService.Remove(id);
            SetTempData(response.Message);

            if (!response.IsSuccessful)
                return RedirectToAction(nameof(Details), new { id });
            if (IsOwnAccount(id)) // the deleted user must not stay logged in
                return RedirectToAction("Logout", "Auth");
            return RedirectToAction(nameof(Index));
        }
    }
}

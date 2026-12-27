using APP.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace MoviesMVC.Controllers
{
    public class DbController : Controller
    {
        private readonly DbContext _db;

        public DbController(DbContext db)
        {
            _db = db;
        }

        // Deletes all of the data and inserts the initial data.
        [Route("SeedDb")]
        public IActionResult Seed()
        {
            // Only admins can seed the database. If there are no users yet, nobody
            // can log in as an admin, therefore the first seed is allowed for everyone.
            if (!User.IsInRole(RoleNames.Admin) && _db.Set<User>().Any())
                return Challenge(); // redirects to login

            var dbFactory = new DbFactory();

            dbFactory.SeedDb();

            return Content("<h1>Database seed successful.</h1>", "text/html", Encoding.UTF8);
        }
    }
}

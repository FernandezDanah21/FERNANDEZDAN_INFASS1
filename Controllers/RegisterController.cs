using FERNANDEZDAN_INFASS1.Models;
using Microsoft.AspNetCore.Mvc;

namespace FERNANDEZDAN_INFASS1.Controllers
{
    public class RegisterController : Controller
    {
        User user = new User();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(
            string Name,
            string Email,
            string Gender,
            int Age,
            string Address,
            string Username,
            string Password)
        {
            string[] fields =
            {
                "Name",
                "Email",
                "Gender",
                "Age",
                "Address",
                "Username",
                "Password"
            };

            object[] values =
            {
                Name,
                Email,
                Gender,
                Age,
                Address,
                Username,
                Password
            };

            return Content(user.getquery(fields, values, "User"));
        }
    }
}

using Leave_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Leave_Management_System.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new TestViewModel
            {
                Name = "ibrahim shaddad",
                DateOfBirth = new DateTime(2010, 11, 8)
            };
            return View(data);
        }
    }
}

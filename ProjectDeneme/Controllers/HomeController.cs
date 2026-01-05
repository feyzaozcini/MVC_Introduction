using Microsoft.AspNetCore.Mvc;
using ProjectDeneme.Data;
using ProjectDeneme.Models;

namespace ProjectDeneme.Controllers
{
    public class HomeController : Controller
    {
        /*public string Index()
        {
            return "Anasayfa";
        }*/

        public IActionResult Index()
        {
            List<string> list = new List<string>
            {
                "Data 1","Data 2","Data 3"
            };

            //model transfer


            return View(list);
        }

        public IActionResult About()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactModel contactModel)
        {
            ContactData.contacts.Add(contactModel);
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}

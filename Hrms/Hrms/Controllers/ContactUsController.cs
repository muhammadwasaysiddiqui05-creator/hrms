using Hrms.Data;
using Hrms.Models.UserModels;
using Microsoft.AspNetCore.Mvc;

namespace Hrms.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactUsController(ApplicationDbContext context)
        {
            _context = context;
        }

            public IActionResult ContactUs()
            {
                return View(); // ye ContactUs/Index.cshtml ko load karega
            }

            [HttpPost]
            public IActionResult Submit(Contactus model)
            {
                if (ModelState.IsValid)
                {
                    _context.ContactMsg.Add(model);
                    _context.SaveChanges();

                    ViewBag.Success = "✅ Your message has been sent successfully!";
                    ModelState.Clear();

                    // 👇 same page par wapas bhejna hai (no redirect, no 404)
                    return View("ContactUs", new Contactus());
                }

                // agar validation fail ho to bhi same page reload kar do
                return View("ContactUs", model);
            }
        }

    }

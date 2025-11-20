using Hrms.Data;
using Hrms.Models.UserModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public HomeController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ---------------- BASIC PAGES ----------------
        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Service() => View();
        public IActionResult Blog() => View();
        public IActionResult BlogSingle() => View();
        public IActionResult Contact() => View();


        public async Task<IActionResult> Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Home");

            var user = await _db.Users.FindAsync(userId);
            if (user == null) return NotFound();

            // Attendance Summary
            var attendanceList = await _db.Attendances
                .Where(a => a.EmployeeId == userId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            int total = attendanceList.Count;
            int present = attendanceList.Count(x => x.CheckIn != null && x.CheckOut != null);
            int absent = total - present;

            ViewBag.TotalDays = total;
            ViewBag.PresentDays = present;
            ViewBag.AbsentDays = absent;
            ViewBag.AttendancePercent = total > 0 ? (present * 100 / total) : 0;

            ViewBag.AttendanceList = attendanceList;

            return View(user);
        }

        // -------------------- Edit Profile (GET) --------------------
        [HttpGet]
        public IActionResult EditProfile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = _db.Users.Find(userId);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(User model, IFormFile ImageFile)
        {
            //if (!ModelState.IsValid) return View(model);

            var user = _db.Users.Find(model.Id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Phone = model.Phone;
            user.Password = model.Password;
            user.Department = model.Department;

            // Image upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var path = Path.Combine(_env.WebRootPath, "images/users", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                user.ImageUrl = "/images/users/" + fileName;
            }

            _db.SaveChanges();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("Profile");
        }





        // ============================================================
        // 🚀 EMPLOYEE TEAMS (CREATE + LIST)
        // ============================================================

        [HttpGet]
        public IActionResult EmployeeTeamsCreate()
        {
            return View(new User());
        }

        [HttpPost]
        public async Task<IActionResult> EmployeeTeamsCreate(User model)
        {
            // IMAGE UPLOAD
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(fs);
                }

                model.ImageUrl = "/images/" + fileName;
            }
            else
            {
                model.ImageUrl = "/images/default-user.png";
            }

            model.Role = "Employee";
            model.DateCreated = DateTime.Now;

            _db.Users.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction("EmployeeTeams");
        }

        public async Task<IActionResult> EmployeeTeams()
        {
            var employees = await _db.Users
                .Where(u => u.Role == "Employee")
                .ToListAsync();

            return View(employees);
        }


        // ============================================================
        // 🚀 LEAVES (CREATE + MY LEAVES)
        // ============================================================

        public IActionResult LeavesCreate()
        {
            ViewBag.Employees = new SelectList(
                _db.Users.Where(x => x.Role == "Employee"), "Id", "FullName"
            );
            ViewBag.Action = "LeavesCreate";
            return View();
        }

        [HttpPost]
        public IActionResult LeavesCreate(int EmployeeId, string LeaveType,
                                          DateTime StartDate, DateTime EndDate)
        {
            var leave = new Leaves
            {
                EmployeeId = EmployeeId,
                LeaveType = LeaveType,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = "Pending"
            };

            _db.Leaves.Add(leave);
            _db.SaveChanges();

            TempData["SuccessMessage"] = "Leave added successfully!";
            return RedirectToAction("MyLeaves", "Home");
        }


        public async Task<IActionResult> MyLeaves()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var leaves = await _db.Leaves
                .Where(x => x.EmployeeId == userId)
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();

            return View(leaves);
        }


        // ============================================================
        // 🚀 ATTENDANCE (MY ATTENDANCE)
        // ============================================================

        public async Task<IActionResult> MyAttendence()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            // DB se attendances fetch karo aur Status field ka use karo
            var data = await _db.Attendances
                .Where(a => a.EmployeeId == userId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            int total = data.Count;
            int present = data.Count(x => x.Status == "Present");
            int absent = data.Count(x => x.Status == "Absent");

            ViewBag.TotalDays = total;
            ViewBag.PresentDays = present;
            ViewBag.AbsentDays = absent;
            ViewBag.AttendancePercent = total > 0 ? (present * 100 / total) : 0;

            return View(data);
        }

        [HttpGet]
        public IActionResult AttendenceCreate()
        {
            var attendence = new Attendence();

            ViewBag.Employees = new SelectList(_db.Users.Where(u => u.Role == "Employee"), "Id", "FullName");
            ViewBag.StatusList = new SelectList(new List<string> { "Present", "Absent" });

            return View(attendence);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AttendenceCreate(int EmployeeId, DateTime Date, TimeSpan? CheckIn, TimeSpan? CheckOut, string Status)
        {
            try
            {
                // Ensure Status is not null
                if (string.IsNullOrEmpty(Status))
                {
                    Status = (CheckIn.HasValue && CheckOut.HasValue) ? "Present" : "Absent";
                }

                var model = new Attendence
                {
                    EmployeeId = EmployeeId,
                    Date = Date,
                    CheckIn = CheckIn,
                    CheckOut = CheckOut,
                    Status = Status
                };
                _db.Attendances.Add(model);
                _db.SaveChanges();
                TempData["SuccessMessage"] = "✅ Attendance saved successfully.";
                return RedirectToAction("MyAttendence");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "❌ Error saving attendance: " + ex.Message;
                ViewBag.Employees = new SelectList(_db.Users.Where(u => u.Role == "Employee"), "Id", "FullName");
                ViewBag.StatusList = new SelectList(new List<string> { "Present", "Absent" });
                return View("AttendenceCreate");
            }
        }



        // ============================================================
        // 🚀 LOGIN / SIGNUP
        // ============================================================

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password!";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role);

            if (user.Role == "Admin")
                return RedirectToAction("Index", "AdminHome");

            return RedirectToAction("Index");
        }


        public IActionResult Signup() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Signup(string fullName, string email, string password)
        {
            if (_db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Email already exists!";
                return View();
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Password = password,
                Role = "Employee",
                DateCreated = DateTime.Now,
                Phone = "",
                Department = "",
                ImageUrl = "/images/default-user.png"
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        // ============================================================
        // 🚀 STATIC PAGES
        // ============================================================

        public IActionResult Reports() => View();
        public IActionResult HRPolicies() => View();
        public IActionResult Support()
        {
            return View();
        }

        // POST: Support
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Support(Support ticket)
        {
            if (ModelState.IsValid)
            {
                _db.Supports.Add(ticket);
                _db.SaveChanges();
                //TempData["Success"] = "Your ticket has been submitted successfully!";
                return RedirectToAction("Support");
            }
            return View(ticket);
        }
        public IActionResult Careers() => View();


        // ============================================================
        // 🚀 CAREERS APPLY
        // ============================================================

        [HttpGet]
        public IActionResult CareersApply(string position = "")
        {
            return View(new CareerApplication { Position = position });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CareersApply(CareerApplication model)
        {
            if (model.ResumeFile != null && model.ResumeFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/resumes");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ResumeFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    await model.ResumeFile.CopyToAsync(fs);
                }

                model.ResumePath = "/uploads/resumes/" + fileName;
            }

            model.DateApplied = DateTime.Now;

            _db.CareerApplications.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Application Submitted Successfully!";
            return RedirectToAction("Careers");
        }
    }
}

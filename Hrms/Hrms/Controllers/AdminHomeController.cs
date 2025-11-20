using Hrms.Data;
using Hrms.Models;
using Hrms.Models.UserModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Controllers
{
    public class AdminHomeController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment env;

        public AdminHomeController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            db = context;
            this.env = env;
        }

        // -------------------- 🏠 ADMIN DASHBOARD --------------------
        public IActionResult Index()
        {
            ViewBag.TotalEmployees = db.Users.Count(u => u.Role == "Employee");
            ViewBag.TotalLeaves = db.Leaves.Count();
            ViewBag.TotalAttendances = db.Attendances.Count();
            ViewBag.TotalAdmins = db.Users.Count(u => u.Role == "Admin");

            ViewBag.RecentUsers = db.Users
                .Where(u => u.Role == "Employee")
                .OrderByDescending(u => u.Id)
                .Take(5)
                .ToList();

            return View();
        }

        // -------------------- 👩‍💼 EMPLOYEE MANAGEMENT --------------------
        public IActionResult Employees()
        {
            var employees = db.Users
                      .Where(u => u.Role == "Employee" || u.Role == "Admin")
                      .ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult EmployeeCreate() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmployeeCreate(User model, IFormFile ImageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please fill all required fields correctly!";
                return View(model);
            }

            // Image upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var path = Path.Combine(env.WebRootPath, "images/users", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                model.ImageUrl = "/images/users/" + fileName;
            }
            else
            {
                model.ImageUrl = "/images/default-user.png";
            }

            model.DateCreated = DateTime.Now;
            db.Users.Add(model);
            await db.SaveChangesAsync();

            TempData["Success"] = "Employee created successfully!";
            return RedirectToAction("Employees");
        }

        [HttpGet]
        public IActionResult EmployeeEdit(int id)
        {
            var emp = db.Users.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmployeeEdit(User model, IFormFile ImageFile)
        {
            //if (!ModelState.IsValid) return View(model);

            var user = db.Users.Find(model.Id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.Department = model.Department;

            // Ensure folder exists
            var folderPath = Path.Combine(env.WebRootPath, "images", "users");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save file
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                // Save path to database
                user.ImageUrl = "/images/users/" + fileName;
            }
            else
            {
                user.ImageUrl = "/images/default-user.png"; // Default image
            }


            // Image upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var path = Path.Combine(env.WebRootPath, "images/users", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                user.ImageUrl = "/images/users/" + fileName;
            }

            db.SaveChanges();
            TempData["Success"] = "Employee updated successfully!";
            return RedirectToAction("Employees");
        }

        public IActionResult EmployeeDelete(int id)
        {
            var emp = db.Users.Find(id);
            if (emp != null)
            {
                db.Users.Remove(emp);
                db.SaveChanges();
                TempData["Success"] = "Employee deleted successfully!";
            }
            return RedirectToAction("Employees");
        }

        public IActionResult EmployeeDetails(int id)
        {
            var emp = db.Users.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // -------------------- 📝 LEAVE MANAGEMENT --------------------
        public IActionResult LeavesIndex()
        {
            var leaves = db.Leaves.Include(l => l.Employee).ToList();
            return View(leaves);
        }

        [HttpGet]
        public IActionResult LeavesCreate()
        {
            ViewBag.Employees = new SelectList(db.Users.Where(u => u.Role == "Employee"), "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LeavesCreate(int EmployeeId, string LeaveType, DateTime StartDate, DateTime EndDate)
        {
            var leave = new Leaves
            {
                EmployeeId = EmployeeId,
                LeaveType = LeaveType,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = "Pending"
            };

            db.Leaves.Add(leave);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Leave added successfully!";
            return RedirectToAction("LeavesIndex");
        }

        [HttpGet]
        public IActionResult LeavesEdit(int id)
        {
            var leave = db.Leaves.Find(id);
            if (leave == null) return NotFound();

            ViewBag.Employees = new SelectList(db.Users.Where(u => u.Role == "Employee"), "Id", "FullName", leave.EmployeeId);
            return View(leave);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LeavesEdit(Leaves leave)
        {
            if (!ModelState.IsValid) return View(leave);

            db.Leaves.Update(leave);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Leave updated successfully!";
            return RedirectToAction("LeavesIndex");
        }

        public IActionResult LeavesDelete(int id)
        {
            var leave = db.Leaves.Find(id);
            if (leave != null)
            {
                db.Leaves.Remove(leave);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Leave deleted successfully!";
            }
            return RedirectToAction("LeavesIndex");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateLeaveStatus(int leaveId, string status)
        {
            var leave = db.Leaves.Find(leaveId);
            if (leave == null) return NotFound();

            leave.Status = status; // "Approved" or "Rejected"
            db.SaveChanges();

            TempData["SuccessMessage"] = $"Leave {status} successfully!";
            return RedirectToAction("LeavesIndex");
        }

        // -------------------- 🕒 ATTENDANCE MANAGEMENT --------------------
        public IActionResult AttendenceIndex()
        {
            var attendances = db.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Employee.Role == "Employee")
                .OrderByDescending(a => a.Date)
                .ToList();
            return View(attendances);
        }

        [HttpGet]
        public IActionResult AttendenceCreate()
        {
            ViewBag.Employees = new SelectList(db.Users.Where(u => u.Role == "Employee"), "Id", "FullName");
            ViewBag.StatusList = new SelectList(new List<string> { "Present", "Absent" });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AttendenceCreate(int EmployeeId, DateTime Date, TimeSpan CheckIn, TimeSpan CheckOut, string Status)
        {
            var model = new Attendence
            {
                EmployeeId = EmployeeId,
                Date = Date,
                CheckIn = CheckIn,
                CheckOut = CheckOut,
                Status = Status
            };
            db.Attendances.Add(model);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Attendance saved successfully!";
            return RedirectToAction("AttendenceIndex");
        }

        [HttpGet]
        public IActionResult AttendenceEdit(int id)
        {
            var data = db.Attendances.Find(id);
            if (data == null) return NotFound();

            ViewBag.Employees = new SelectList(db.Users.Where(u => u.Role == "Employee"), "Id", "FullName", data.EmployeeId);
            ViewBag.StatusList = new SelectList(new List<string> { "Present", "Absent" }, data.Status);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AttendenceEdit(int Id, int EmployeeId, DateTime Date, TimeSpan CheckIn, TimeSpan CheckOut, string Status)
        {
            var data = db.Attendances.Find(Id);
            if (data == null) return NotFound();

            data.EmployeeId = EmployeeId;
            data.Date = Date;
            data.CheckIn = CheckIn;
            data.CheckOut = CheckOut;
            data.Status = Status;

            db.SaveChanges();
            TempData["SuccessMessage"] = "Attendance updated successfully!";
            return RedirectToAction("AttendenceIndex");
        }

        public IActionResult AttendenceDelete(int id)
        {
            var data = db.Attendances.Find(id);
            if (data != null)
            {
                db.Attendances.Remove(data);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Attendance deleted successfully!";
            }
            return RedirectToAction("AttendenceIndex");
        }

        public IActionResult AttendenceDetails(int id)
        {
            var data = db.Attendances.Include(a => a.Employee).FirstOrDefault(a => a.Id == id);
            if (data == null) return NotFound();
            return View(data);
        }

        // -------------------- 💼 CAREERS --------------------
        public async Task<IActionResult> CareersFetch()
        {
            var careers = await db.CareerApplications.OrderByDescending(c => c.DateApplied).ToListAsync();
            return View(careers);
        }

        public IActionResult CareersDelete(int id)
        {
            var data = db.CareerApplications.Find(id);
            if (data != null)
            {
                db.CareerApplications.Remove(data);
                db.SaveChanges();
            }
            return RedirectToAction("CareersFetch");
        }
    }
}

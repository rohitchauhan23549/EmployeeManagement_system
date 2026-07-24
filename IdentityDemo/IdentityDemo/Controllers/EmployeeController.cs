//using IdentityDemo.DataModels;
//using IdentityDemo.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace IdentityDemo.Controllers
//{
//    [Authorize]
//    public class EmployeeController : Controller
//    {
//        private readonly AppDbContext context;
//        public EmployeeController(AppDbContext context)
//        {
//            this.context = context;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }

//        // GET: Employee
//        //[Authorize]
//        [HttpGet]
//        public async Task<IActionResult> List()
//        {
//            var employees = await context.Employees.ToListAsync();

//            return View(employees);
//        }
//        // GET: Employee/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id != null)
//            {

//                var employee = await context.Employees.FirstOrDefaultAsync(item => item.Id == id);

//                if (employee != null)
//                {
//                    return View(employee);
//                }
//                else
//                {
//                    TempData["Message"] = "Record not found for Id :" + id;
//                    return RedirectToAction("List");
//                }
//            }
//            TempData["Message"] = "Please pass Id to Search Information";

//            return RedirectToAction("List");
//        }
//        // GET: Employee/Create
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Employee/Create
//        [HttpPost]
//        public async Task<IActionResult> Create(Employee employee)
//        {
//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    context.Employees.Add(employee);
//                    await context.SaveChangesAsync();
//                    TempData["Success"] = "Employee added successfully!...";
//                    return RedirectToAction("List");
//                }
//                catch (Exception ex)
//                {
//                    TempData["Message"] = "Please check Id not inserted data" + ex.Message;
//                }
//            }

//            return View(employee);
//        }

//        // GET: Employee
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id != null)
//            {

//                var employee = await context.Employees.FindAsync(id);

//                if (employee!= null) { 
//                    return View(employee);
//                }

//                else
//                {
//                    TempData["Message"] = "Unable to find record for Id :" + id;
//                    return RedirectToAction("List");
//                }

//            }
//            TempData["Message"] = "Please pass Id to Edit Data...";
//            return RedirectToAction("List");
//        }

//        // POST: Edit employee
//        [HttpPost]
//        public async Task<IActionResult> Edit(Employee employee)
//        {
//            if(ModelState.IsValid){
//                try
//                {
//                    context.Employees.Update(employee);
//                    await context.SaveChangesAsync();
//                    TempData["Success"] = "Employee Details Updated...";
//                    return RedirectToAction("List");
//                }
//                catch (Exception ex)
//                {
//                    TempData["Message"] = "Update failed: " + ex.Message;
//                }
//            }

//            return View(employee); // validation fail ho jaye to return 
//        }

//        // GET: Employee/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id != null)
//            {
//                var employee = await context.Employees.FirstOrDefaultAsync(item => item.Id == id);
//                if (employee != null)
//                {
//                    return View(employee);
//                }
//                else
//                {
//                    TempData["Message"] = "Please check your Id Wrong :" + id;
//                    return RedirectToAction("List");
//                }
//            }
//            TempData["Message"] = "Please pass Correct Id for delte...";
//            return RedirectToAction("List");
//        }

//        // POST: Employee/Delete/5
//        [HttpPost]
//        public async Task<IActionResult> Delete(Employee employee)
//        {
//            var empl = await context.Employees.FindAsync(employee.Id);
//            if (empl != null)
//            {
//                context.Employees.Remove(empl);
//                await context.SaveChangesAsync();
//                TempData["Success"] = "Employee deatils deleted....";
//                return RedirectToAction("List");
//            }
//            return View(empl);
//        }
//    }
//}
//using IdentityDemo.DataModels;
//using IdentityDemo.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace IdentityDemo.Controllers
//{
//    [Authorize]
//    public class EmployeeController : Controller
//    {
//        private readonly AppDbContext context;
//        public EmployeeController(AppDbContext context)
//        {
//            this.context = context;
//        }

//        // List all employees with Department
//        public async Task<IActionResult> List()
//        {
//            var employees = await context.Employees
//                .Include(e => e.Department)
//                .ToListAsync();
//            return View(employees);
//        }

//        // Details
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return RedirectToAction("List");

//            var employee = await context.Employees
//                .Include(e => e.Department)
//                .FirstOrDefaultAsync(e => e.Id == id);

//            if (employee == null) return RedirectToAction("List");

//            return View(employee);
//        }

//        // GET Create
//        public IActionResult Create()
//        {
//            ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName");
//            return View();
//        }

//        // POST Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Employee employee)
//        {
//            if (!ModelState.IsValid)
//            {
//                ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
//                return View(employee);
//            }

//            context.Employees.Add(employee);
//            await context.SaveChangesAsync();

//            TempData["Success"] = "Employee added successfully!";
//            return RedirectToAction("List");
//        }

//        //[HttpPost]
//        //[ValidateAntiForgeryToken]
//        //public async Task<IActionResult> Create(Employee employee)
//        //{
//        //    Console.WriteLine($"FullName: {employee.FullName}");
//        //    Console.WriteLine($"Email: {employee.Email}");
//        //    Console.WriteLine($"Salary: {employee.Salary}");
//        //    Console.WriteLine($"DepartmentId: {employee.DepartmentId}");

//        //    if (!ModelState.IsValid)
//        //    {
//        //        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
//        //        foreach (var err in errors)
//        //            Console.WriteLine("Model Error: " + err);

//        //        ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
//        //        return View(employee);
//        //    }

//        //    context.Employees.Add(employee);
//        //    await context.SaveChangesAsync();
//        //    TempData["Success"] = "Employee added successfully!";
//        //    return RedirectToAction("List");
//        //}



//        // GET Edit
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return RedirectToAction("List");

//            var employee = await context.Employees.FindAsync(id);
//            if (employee == null) return RedirectToAction("List");

//            ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
//            return View(employee);
//        }

//        // POST Edit
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(Employee employee)
//        {
//            if (!ModelState.IsValid)
//            {
//                ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
//                return View(employee);
//            }

//            context.Employees.Update(employee);
//            await context.SaveChangesAsync();

//            TempData["Success"] = "Employee updated successfully!";
//            return RedirectToAction("List");
//        }


//        // GET Delete
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return RedirectToAction("List");

//            var employee = await context.Employees
//                .Include(e => e.Department)
//                .FirstOrDefaultAsync(e => e.Id == id);

//            if (employee == null) return RedirectToAction("List");

//            return View(employee);
//        }

//        // POST Delete
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var employee = await context.Employees.FindAsync(id);
//            if (employee != null)
//            {
//                context.Employees.Remove(employee);
//                await context.SaveChangesAsync();
//                TempData["Success"] = "Employee deleted successfully!";
//            }
//            return RedirectToAction("List");
//        }
//    }
//}


// new Controller Admin
using IdentityDemo.DataModels;
using IdentityDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IdentityDemo.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext context;
        public EmployeeController(AppDbContext context)
        {
            this.context = context;
        }

        // List all employees (User + Admin)
        public async Task<IActionResult> List()
        {
            var employees = await context.Employees
                .Include(e => e.Department)
                .ToListAsync();

            return View(employees);
        }

        // Details (User + Admin)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var employee = await context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return RedirectToAction("List");

            return View(employee);
        }

        // Create GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        // Create POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
                return View(employee);
            }

            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            TempData["Success"] = "Employee added successfully!";
            return RedirectToAction("List");
        }

        // Edit GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var employee = await context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction("List");

            ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // Edit POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
                return View(employee);
            }

            context.Employees.Update(employee);
            await context.SaveChangesAsync();

            TempData["Success"] = "Employee updated successfully!";
            return RedirectToAction("List");
        }

        // Delete GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var employee = await context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return RedirectToAction("List");

            return View(employee);
        }

        // Delete POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee != null)
            {
                context.Employees.Remove(employee);
                await context.SaveChangesAsync();
                TempData["Success"] = "Employee deleted successfully!";
            }

            return RedirectToAction("List");
        }
    }
}

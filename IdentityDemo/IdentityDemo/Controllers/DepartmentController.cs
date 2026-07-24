//using IdentityDemo.DataModels;
//using IdentityDemo.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace IdentityDemo.Controllers
//{
//    [Authorize(Roles = "Admin")]
//    public class DepartmentController : Controller
//    {
//        private readonly AppDbContext context;

//        public DepartmentController(AppDbContext context)
//        {
//            this.context = context;
//        }

//        // List all departments
//        public async Task<IActionResult> List()
//        {
//            var departments = await context.Departments.ToListAsync();
//            return View(departments);
//        }

//        // GET Create
//        [Authorize(Roles = "Admin")]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST Create
//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Department dept)
//        {
//            if (ModelState.IsValid)
//            {
//                context.Departments.Add(dept);
//                await context.SaveChangesAsync();
//                TempData["Success"] = "Department added successfully!";
//                return RedirectToAction("List");
//            }
//            return View(dept);
//        }

//        // GET Edit
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return RedirectToAction("List");
//            var dept = await context.Departments.FindAsync(id);
//            if (dept == null) return RedirectToAction("List");
//            return View(dept);
//        }

//        // POST Edit
//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(Department dept)
//        {
//            if (ModelState.IsValid)
//            {
//                context.Departments.Update(dept);
//                await context.SaveChangesAsync();
//                TempData["Success"] = "Department updated successfully!";
//                return RedirectToAction("List");
//            }
//            return View(dept);
//        }

//        // GET Delete
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return RedirectToAction("List");
//            var dept = await context.Departments.FindAsync(id);
//            if (dept == null) return RedirectToAction("List");
//            return View(dept);
//        }

//        // POST Delete
//        [Authorize(Roles = "Admin")]
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var dept = await context.Departments.FindAsync(id);
//            if (dept != null)
//            {
//                context.Departments.Remove(dept);
//                await context.SaveChangesAsync();
//                TempData["Success"] = "Department deleted successfully!";
//            }
//            return RedirectToAction("List");
//        }
//    }
//}




using IdentityDemo.DataModels;
using IdentityDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityDemo.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly AppDbContext context;

        public DepartmentController(AppDbContext context)
        {
            this.context = context;
        }

        // List (User + Admin)
        public async Task<IActionResult> List()
        {
            var departments = await context.Departments.ToListAsync();
            return View(departments);
        }

        // Details (User + Admin)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var dept = await context.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (dept == null) return RedirectToAction("List");

            return View(dept);
        }

        // Create GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // Create POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department dept)
        {
            if (!ModelState.IsValid)
            {
                return View(dept);
            }

            context.Departments.Add(dept);
            await context.SaveChangesAsync();

            TempData["Success"] = "Department added successfully!";
            return RedirectToAction("List");
        }

        // Edit GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var dept = await context.Departments.FindAsync(id);

            if (dept == null) return RedirectToAction("List");

            return View(dept);
        }

        // Edit POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department dept)
        {
            if (!ModelState.IsValid)
            {
                return View(dept);
            }

            context.Departments.Update(dept);
            await context.SaveChangesAsync();

            TempData["Success"] = "Department updated successfully!";
            return RedirectToAction("List");
        }

        // Delete GET (Admin Only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return RedirectToAction("List");

            var dept = await context.Departments.FindAsync(id);

            if (dept == null) return RedirectToAction("List");

            return View(dept);
        }

        // Delete POST (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var dept = await context.Departments.FindAsync(id);

            if (dept != null)
            {
                context.Departments.Remove(dept);
                await context.SaveChangesAsync();
                TempData["Success"] = "Department deleted successfully!";
            }

            return RedirectToAction("List");
        }
    }
}

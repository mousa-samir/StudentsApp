using Microsoft.AspNetCore.Mvc;
using StudentsApp.Models;
using StudentsApp.Services;

namespace StudentsApp.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    // GET: Students
    public async Task<IActionResult> Index()
    {
        var students = await _service.GetAllStudentsAsync();
        return View(students);
    }

    // GET: Students/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var student = await _service.GetStudentByIdAsync(id);
        if (student is null)
            return NotFound();

        return View(student);
    }

    // GET: Students/Create
    public IActionResult Create()
    {
        return View(new Student { EnrollmentDate = DateTime.Today });
    }

    // POST: Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (!ModelState.IsValid)
            return View(student);

        await _service.CreateStudentAsync(student);
        TempData["Success"] = "تم إضافة الطالب بنجاح";
        return RedirectToAction(nameof(Index));
    }

    // GET: Students/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var student = await _service.GetStudentByIdAsync(id);
        if (student is null)
            return NotFound();

        return View(student);
    }

    // POST: Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(student);

        var exists = await _service.StudentExistsAsync(id);
        if (!exists)
            return NotFound();

        await _service.UpdateStudentAsync(student);
        TempData["Success"] = "تم تعديل بيانات الطالب بنجاح";
        return RedirectToAction(nameof(Index));
    }

    // GET: Students/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _service.GetStudentByIdAsync(id);
        if (student is null)
            return NotFound();

        return View(student);
    }

    // POST: Students/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteStudentAsync(id);
        TempData["Success"] = "تم حذف الطالب بنجاح";
        return RedirectToAction(nameof(Index));
    }
}

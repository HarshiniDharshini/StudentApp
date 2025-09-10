using Microsoft.AspNetCore.Mvc;
using YourApp.Models;
using YourApp.Repository;
namespace YourApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IGenericRepository<Student> _repository;
        public StudentsController(IGenericRepository<Student> repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            var students = _repository.GetAll();
            return View(students);
        }
        public IActionResult Details(int id)
        {
            var student = _repository.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }
        public IActionResult Create() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _repository.Insert(student);
                _repository.Save();
                TempData["Success"] = "Student added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
        public IActionResult Edit(int id)
        {
            var student = _repository.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _repository.Update(student);
                _repository.Save();
                TempData["Success"] = "Student updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
        public IActionResult Delete(int id)
        {
            var student = _repository.GetById(id);
            if (student == null)
            {
                TempData["Error"] = "Student not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _repository.GetById(id);
            if (student == null)
            {
                TempData["Error"] = "Student not found!";
                return RedirectToAction(nameof(Index));
            }
            _repository.Delete(id);
            _repository.Save();
            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}

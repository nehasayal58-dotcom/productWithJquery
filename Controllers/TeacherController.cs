using Microsoft.AspNetCore.Mvc;
using practice_project.Data.Repositories;
using practice_project.Models;

namespace practice_project.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ITeacherRepository _teacherRepo;
        private readonly ISubjectRepository _subjectRepo;

        public TeacherController(ITeacherRepository teacherRepo,
                                 ISubjectRepository subjectRepo)
        {
            _teacherRepo = teacherRepo;
            _subjectRepo = subjectRepo;
        }

        public IActionResult Index()
        {
            return View(_teacherRepo.GetAll());
        }

        public IActionResult Create()
        {
            ViewBag.Subjects = _subjectRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Teacher teacher)
        {
            _teacherRepo.Add(teacher);
            return RedirectToAction(nameof(Index));
        }
    }
}

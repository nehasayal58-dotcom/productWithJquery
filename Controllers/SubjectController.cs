using Microsoft.AspNetCore.Mvc;
using practice_project.Data.Repositories;
using practice_project.Models;

namespace practice_project.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ISubjectRepository _repo;
        public SubjectController(ISubjectRepository repo)
        {
                _repo=repo;
        }
        public IActionResult Index()
        {
            return View(_repo.GetAll());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Subject subject)
        {
            _repo.Add(subject);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            return View(_repo.GetById(id));
        }

        [HttpPost]
        public IActionResult Edit(Subject subject)
        {
            _repo.Update(subject);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}

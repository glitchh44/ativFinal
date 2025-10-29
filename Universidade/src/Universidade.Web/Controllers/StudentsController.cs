using Microsoft.AspNetCore.Mvc;
using Universidade.Application.Services;
using Universidade.Application.ViewModels;

namespace Universidade.Web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentService _service;
        public StudentsController(StudentService service) => _service = service;

        public async Task<IActionResult> Index() => View(await _service.GetAllAsync());
        public IActionResult Create() => View(new StudentVM { BirthDate = DateTime.Today.AddYears(-18) });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _service.CreateAsync(vm);
                TempData["Message"] = "Aluno cadastrado!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Edit(Guid id) =>
            (await _service.GetAsync(id)) is { } vm ? View(vm) : NotFound();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, StudentVM vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _service.UpdateAsync(vm);
                TempData["Message"] = "Aluno atualizado!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Details(Guid id) =>
            (await _service.GetAsync(id)) is { } vm ? View(vm) : NotFound();

        public async Task<IActionResult> Delete(Guid id) =>
            (await _service.GetAsync(id)) is { } vm ? View(vm) : NotFound();

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _service.DeleteAsync(id);
            TempData["Message"] = "Aluno excluído!";
            return RedirectToAction(nameof(Index));
        }
    }
}

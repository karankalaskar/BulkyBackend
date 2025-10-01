using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.ViewModels;
using Bulky.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bulkyweb.Controllers
{
    [Authorize(Roles = SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CompanyController(ICompanyRepository companyRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _companyRepository = companyRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: Upsert (Create or Edit)
        [HttpGet]
        public IActionResult Upsert(int? id)
        {
            Company company = new Company();

            if (id == null || id == 0)
            {
                // Create
                return View(company);
            }
            else
            {
                // Edit
                company = _companyRepository.Get(u => u.Id == id);
                if (company == null)
                {
                    return NotFound();
                }
                return View(company);
            }
        }

        // POST: Upsert (Create or Edit)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Company companyObj)
        {
            if (ModelState.IsValid)
            {
                if (companyObj.Id == 0)
                {
                    _companyRepository.Add(companyObj);
                }
                else
                {
                    _companyRepository.Update(companyObj);
                }

                _companyRepository.Save();
                TempData["success"] = "Company saved successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(companyObj);
        }

        // API Call - Get All
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var companies = _companyRepository.GetAll().ToList();
                return Json(new { data = companies });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<Company>(), error = ex.Message });
            }
        }

        // API Call - Delete
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return Json(new { success = false, message = "Invalid ID" });

            var company = _companyRepository.Get(p => p.Id == id);
            if (company == null)
                return Json(new { success = false, message = "Company not found" });

            
            _companyRepository.Remove(company);
            _companyRepository.Save();

            return Json(new { success = true, message = "Company deleted successfully" });
        }
    }
}

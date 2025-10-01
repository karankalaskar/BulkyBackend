using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.ViewModels;
using Bulky.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bulkyweb.Controllers
{
    //[Authorize(Roles = SD.Role_Admin)]
    //[Route("api/[controller]")]
    [ApiController]   // ✅ Important for API behavior
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IProductRepository _productRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IRepository<Product> productRepo,
            IRepository<Category> categoryRepo,
            IWebHostEnvironment webHostEnvironment,
            IProductRepository productRepository)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _webHostEnvironment = webHostEnvironment;
            _productRepository = productRepository;
        }

        //public IActionResult Index()
        //{
        //    return Ok();
        //}

        [HttpGet("Details/{id}")]
        public IActionResult Details(int? id)
        {
            if (id == null || id == 0) return NotFound();
            var product = _productRepo.Get(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        public IActionResult Upsert(int? id)
        {
            ProductVm obj = new()
            {
                Product = new Product(),
                CategoryList = _categoryRepo.GetAll().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                })
            };

            if (id != null && id != 0)
            {
                obj.Product = _productRepo.Get(p => p.Id == id);
                if (obj.Product == null) return NotFound();
            }

            return Ok(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVm obj, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var path = Path.Combine(wwwRootPath, "Images/product");

                    Directory.CreateDirectory(path);
                    using var fs = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                    file.CopyTo(fs);

                    if (obj.Product.Id != 0 && !string.IsNullOrEmpty(obj.Product.ImageUrl))
                    {
                        var oldImage = Path.Combine(wwwRootPath, obj.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImage)) System.IO.File.Delete(oldImage);
                    }

                    obj.Product.ImageUrl = @"\Images\product\" + fileName;
                }

                if (obj.Product.Id == 0)
                {
                    _productRepo.Add(obj.Product);
                }
                else
                {
                    _productRepository.Update(obj.Product);
                }

                _productRepo.Save();


                return Ok(new { success = true, message = "Product saved successfully!" });
            }

            return Ok(new { success = false, message = "Invalid data." });
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                var products = _productRepo.GetAll(includeProperties: "Category").ToList();
                return Ok(new { data = products });
            }
            catch (Exception ex)
            {
                return Ok(new { data = new List<Product>(), error = ex.Message });
            }
        }

        [HttpDelete ("delete/{id}")]
        public IActionResult Delete(int id)
        {
            if ( id == 0) return Ok(new { success = false, message = "Invalid ID" });

            var product = _productRepo.Get(p => p.Id == id);
            if (product == null) return Ok(new { success = false, message = "Product not found" });

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, product.ImageUrl.TrimStart('\\'));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _productRepo.Remove(product);
            _productRepo.Save();

            return Ok(new { success = true, message = "Product deleted successfully" });
        }
    }
}

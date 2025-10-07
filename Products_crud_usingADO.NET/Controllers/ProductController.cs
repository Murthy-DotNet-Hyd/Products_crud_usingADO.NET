using Microsoft.AspNetCore.Mvc;
using Products_crud_usingADO.NET.Models;

namespace Products_crud_usingADO.NET.Controllers
{
    public class ProductController : Controller
    {

        private readonly IProductsRepository repo;

        public ProductController()
        {
            repo = new ProductsRepository(); 
        }
        public IActionResult Index()
        {
            return View(repo.GetAll());
        }
        public IActionResult Details(int id)
        {
            var product = repo.GetById(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            repo.Add(product);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = repo.GetById(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            repo.Update(product);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Product product)
        {
            repo.Delete(product.ID);
            return RedirectToAction("Index");
        }
    }
}

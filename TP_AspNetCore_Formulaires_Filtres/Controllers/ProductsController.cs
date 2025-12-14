using Microsoft.AspNetCore.Mvc;
using TP_AspNetCore_Formulaires_Filtres.Filters;
using TP_AspNetCore_Formulaires_Filtres.Models;

namespace TP_AspNetCore_Formulaires_Filtres.Controllers
{
    [AuthFilter]
    public class ProductsController : Controller
    {
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            return View(_products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product, List<string> optionsPaiement)
        {
            if (ModelState.IsValid)
            {
                product.Id = _nextId++;
                product.OptionsPaiement = optionsPaiement ?? new List<string>();
                _products.Add(product);

                TempData["Message"] = "Produit ajouté avec succès!";
                return RedirectToAction("Index");
            }
            return View(product);
        }
    }
}
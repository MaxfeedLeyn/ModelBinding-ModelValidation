using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers
{
    public class ProductsController : Controller
    {
        private readonly List<Product> myProducts;

        public ProductsController(Data data)
        {
            myProducts = data.Products;
        }

        public IActionResult Index()
        {
            return View(myProducts);
        }

        public IActionResult View(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod != null)
            {
                return View(prod);
            }

            return View("NotExists");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod != null)
            {
                return View(prod);
            }

            return View("NotExists");
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            int index = myProducts.FindIndex(p => p.Id == product.Id);
            if (index < 0)
            {
                return View("NotExists");
            }

            myProducts[index] = product;
            return RedirectToAction("View", new { id = product.Id });
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Product { Id = NextId() });
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            product.Id = NextId();
            myProducts.Add(product);
            return RedirectToAction("View", new { id = product.Id });
        }

        public IActionResult Delete(int id)
        {
            Product prod = myProducts.Find(p => p.Id == id);
            if (prod != null)
            {
                myProducts.Remove(prod);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditPrices(Product.Category type)
        {
            return View(BuildPriceModel(type));
        }

        [HttpPost]
        public IActionResult EditPrices(PriceEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Names are read-only, so always restore them from the store.
                foreach (var item in model.Items)
                {
                    item.Name = myProducts.Find(p => p.Id == item.Id)?.Name;
                }
                return View(model);
            }

            foreach (var item in model.Items)
            {
                Product prod = myProducts.Find(p => p.Id == item.Id && p.Type == model.Type);
                if (prod != null)
                {
                    prod.Price = item.Price;
                }
            }

            return RedirectToAction("Index");
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private PriceEditViewModel BuildPriceModel(Product.Category type)
        {
            return new PriceEditViewModel
            {
                Type = type,
                Items = myProducts.Where(p => p.Type == type)
                    .Select(p => new PriceEditItem { Id = p.Id, Name = p.Name, Price = p.Price })
                    .ToList()
            };
        }

        private int NextId()
        {
            return myProducts.Any() ? myProducts.Max(p => p.Id) + 1 : 1;
        }
    }
}

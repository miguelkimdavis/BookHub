using BookHub.Data;
using BookHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookHub.Controllers
{
    public class CategoryController : Controller
    {
        private readonly BookHubDbContext _bookHubDbContext;

        public CategoryController(BookHubDbContext bookHubDbContext)
        {
            _bookHubDbContext = bookHubDbContext;            
        }

        public IActionResult Index()
        {
            List<Category> categories = _bookHubDbContext.Categories.ToList();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using project.AppData;
using project.Controllers;
using project.Models;

namespace project.Components
{
    public class CategoryViewComponent : ViewComponent
    {
        //public IViewComponentResult Invoke()
        //{
        //    return View("Default", category);
        //}
        private readonly AppDBContext _db;
        private object _context;

        public CategoryViewComponent( AppDBContext context)
        {
     
            this._db = context;
        }

        public object Categories { get; private set; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Category> categories = await this._db.Categories.ToListAsync();
            return View( categories);
        }
    }
}
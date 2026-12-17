using Microsoft.AspNetCore.Mvc;
using DataLayer.EfCode;
using ServiceLayer.BookServices;
using ServiceLayer.BookServices.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Controllers
{
    public class HomeController : BaseTraceController
    {
        EfCoreContext _context;

        public HomeController(EfCoreContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(SortFilterPageOptions options)
        {
            var listService = new ListBooksService(_context);

            var bookList = await listService
                .SortFilterPages(options)
                .ToListAsync();

            SetupTraceInfo();

            return View(new BookListCombinedDto(options, bookList));
        }

        [HttpGet]
        public JsonResult GetFilterSearchContent(SortFilterPageOptions options)
        {
            var service = new BookFilterDropdownService(_context);

            return Json(new { Result = service.GetFilterDropDownValues(options.FilterBy) });
        }
    }
}

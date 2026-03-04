using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages
{

    public class IndexModel : PageModel
    {
        private readonly LibraryDbContext _db;
        public int PublicationsCount { get; set; }

        public IndexModel(LibraryDbContext db)
        {
            _db = db;
        }
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;

        }

        public void OnGet()
        {
            PublicationsCount = _db.Publications.Count();
        }
    }
}

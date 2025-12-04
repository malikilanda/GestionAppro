using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionApprovisionnements.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApproService _service;
        public List<Approvisionnement> ListeFiltrees { get; set; } = new();

        [BindProperty(SupportsGet = true)] public DateTime? DateDu { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? DateAu { get; set; }

        public IndexModel(ApproService service) => _service = service;

        public void OnGet()
        {
            var toutes = _service.GetAll().OrderByDescending(x => x.Date).ToList();

            if (DateDu.HasValue)
                toutes = toutes.Where(x => x.Date >= DateDu.Value.Date).ToList();
            if (DateAu.HasValue)
                toutes = toutes.Where(x => x.Date <= DateAu.Value.Date).ToList();

            ListeFiltrees = toutes;
        }

        public IActionResult OnPostDelete(int id)
        {
            _service.Delete(id);
            return RedirectToPage();
        }
    }
}
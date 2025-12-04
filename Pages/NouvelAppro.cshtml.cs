using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace GestionApprovisionnements.Pages
{
    public class NouvelApproModel : PageModel
    {
        private readonly ApproService _service;

        [BindProperty] public Approvisionnement Appro { get; set; } = new();
        [BindProperty] public string LignesJson { get; set; } = "";

        public string RefGeneree => $"APP-{DateTime.Now:yyyy}-{_service.GetAll().Count(x => x.Date.Year == DateTime.Now.Year) + 1:D3}";

        public NouvelApproModel(ApproService service) => _service = service;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            if (!string.IsNullOrEmpty(LignesJson))
            {
                var lignes = JsonConvert.DeserializeObject<List<LigneArticle>>(LignesJson);
                Appro.Articles.AddRange(lignes);
            }

            _service.Add(Appro);
            return RedirectToPage("/Index");
        }
    }
}
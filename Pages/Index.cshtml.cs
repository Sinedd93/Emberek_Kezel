using Emberek_Project.Models;
using Emberek_Project.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Emberek_Project.Pages
{
    public class IndexModel : PageModel
    {

        #region Adattagok
        private readonly Services service;

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        public string Nev { get; set; } = string.Empty;

        [BindProperty]
        public DateTime SzulIdo { get; set; } = DateTime.Now;

        [BindProperty]
        public double SulyKg { get; set; } = 0;

        [BindProperty]
        public double MagassagCm { get; set; } = 0;

        public List<Emberek> EmberLista { get; set; } = new List<Emberek>();

        [BindProperty]
        public string SikeresUzenet { get; set; } = string.Empty;


        [BindProperty]
        public string SikertelenUzenet { get; set; } = string.Empty;

        #endregion

        #region Konstruktor
        public IndexModel(Services service)
        {
            this.service = service;
        }
        #endregion

        public void OnGet()
        {
            EmberLista = service.ABEmberek();
        }

        #region Alprogramok
        public IActionResult OnPostAdd()
        {
            string uzenet = service.AddEmber(Nev, SzulIdo, SulyKg, MagassagCm);

            if(uzenet != null)
            {
                SikertelenUzenet = uzenet;
            }
            else
            {
                SikeresUzenet = "Sikeres hozzáadás!";
            }

            EmberLista = service.ABEmberek();

            Nev = "";
            SzulIdo = DateTime.Now;
            SulyKg = 0;
            MagassagCm = 0;

            return Page();
        }
        public IActionResult OnPostUpdate()
        {
            string uzenet = service.UpdateEmber(Id, Nev, SzulIdo, SulyKg, MagassagCm);

            if (uzenet != null)
            {
                SikertelenUzenet = uzenet;
            }
            else
            {
                SikeresUzenet = "Sikeres módosítás!";
            }
            EmberLista = service.ABEmberek();

            Nev = "";
            SzulIdo = DateTime.Now;
            SulyKg = 0;
            MagassagCm = 0;

            return Page();
        }
        public IActionResult OnPostDelete()
        {
            string uzenet = service.DeleteEmber(Id);

            if (uzenet != null)
            {
                SikertelenUzenet = uzenet;
            }
            else
            {
                SikeresUzenet = "Sikeres törlés!";
            }

            EmberLista = service.ABEmberek();

            Nev = "";
            SzulIdo = DateTime.Now;
            SulyKg = 0;
            MagassagCm = 0;

            return Page();
        }
        #endregion
    }
}

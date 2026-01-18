using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ConfiguratorAuto.Data;
using ConfiguratorAuto.Models;

namespace ConfiguratorAuto.Pages.Masini
{
    public class CreateModel : MasinaDotariPageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public CreateModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["MarcaID"] = new SelectList(_context.Marca, "ID", "Nume");

            var clientList = _context.Client.Select(x => new {
                x.ID,
                FullName = x.Nume + " " + x.Prenume
            });
            ViewData["ClientID"] = new SelectList(clientList, "ID", "FullName");

            var masina = new Masina();
            masina.MasinaDotari = new List<MasinaDotare>();
            PopulateAssignedDotareData(_context, masina);

            return Page();
        }

        [BindProperty]
        public Masina Masina { get; set; }
        public async Task<IActionResult> OnPostAsync(string[] selectedDotari)
        {
            if (selectedDotari != null)
            {
                Masina.MasinaDotari = new List<MasinaDotare>();
                foreach (var dotare in selectedDotari)
                {
                    var dotareToAdd = new MasinaDotare
                    {
                        DotareID = int.Parse(dotare)
                    };
                    Masina.MasinaDotari.Add(dotareToAdd);
                }
            }

            if (string.IsNullOrEmpty(Masina.Model))
            {
                PopulateListele();
                return Page();
            }

            _context.Masina.Add(Masina);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateListele()
        {
            ViewData["MarcaID"] = new SelectList(_context.Marca, "ID", "Nume");
            var clientList = _context.Client.Select(x => new {
                x.ID,
                FullName = x.Nume + " " + x.Prenume
            });
            ViewData["ClientID"] = new SelectList(clientList, "ID", "FullName");
            PopulateAssignedDotareData(_context, Masina);
        }
    }
}

using ConfiguratorAuto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConfiguratorAuto.Pages.Masini
{
    public class EditModel : MasinaDotariPageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public EditModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Masina Masina { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Masina = await _context.Masina
                .Include(m => m.Marca)
                .Include(m => m.Client)
                .Include(m => m.MasinaDotari).ThenInclude(md => md.Dotare)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Masina == null)
            {
                return NotFound();
            }

            PopulateAssignedDotareData(_context, Masina);

            ViewData["MarcaID"] = new SelectList(_context.Marca, "ID", "Nume");

            var clientList = _context.Client.Select(x => new {
                x.ID,
                FullName = x.Nume + " " + x.Prenume
            });
            ViewData["ClientID"] = new SelectList(clientList, "ID", "FullName");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedDotari)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masinaToUpdate = await _context.Masina
                .Include(m => m.Marca)
                .Include(m => m.Client)
                .Include(m => m.MasinaDotari).ThenInclude(md => md.Dotare)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (masinaToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Masina>(
                masinaToUpdate,
                "Masina",
                i => i.Model, i => i.AnulFabricarii, i => i.MarcaID, i => i.ClientID))
            {
                UpdateMasinaDotari(_context, selectedDotari, masinaToUpdate);

                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            UpdateMasinaDotari(_context, selectedDotari, masinaToUpdate);
            PopulateAssignedDotareData(_context, masinaToUpdate);

            ViewData["MarcaID"] = new SelectList(_context.Marca, "ID", "Nume");
            var clientList = _context.Client.Select(x => new { x.ID, FullName = x.Nume + " " + x.Prenume });
            ViewData["ClientID"] = new SelectList(clientList, "ID", "FullName");

            return Page();
        }
    }
}
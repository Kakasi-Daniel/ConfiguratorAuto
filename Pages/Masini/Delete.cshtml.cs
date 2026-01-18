using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ConfiguratorAuto.Data;
using ConfiguratorAuto.Models;

namespace ConfiguratorAuto.Pages.Masini
{
    public class DeleteModel : PageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public DeleteModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Masina Masina { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Masina = await _context.Masina
                .Include(m => m.Marca)
                .Include(m => m.Client)
                .Include(m => m.MasinaDotari).ThenInclude(md => md.Dotare)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Masina == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masina = await _context.Masina.FindAsync(id);
            if (masina != null)
            {
                Masina = masina;
                _context.Masina.Remove(Masina);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

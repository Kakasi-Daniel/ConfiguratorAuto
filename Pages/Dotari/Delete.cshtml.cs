using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ConfiguratorAuto.Data;
using ConfiguratorAuto.Models;

namespace ConfiguratorAuto.Pages.Dotari
{
    public class DeleteModel : PageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public DeleteModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dotare Dotare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dotare = await _context.Dotare.FirstOrDefaultAsync(m => m.ID == id);

            if (dotare == null)
            {
                return NotFound();
            }
            else
            {
                Dotare = dotare;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dotare = await _context.Dotare.FindAsync(id);
            if (dotare != null)
            {
                Dotare = dotare;
                _context.Dotare.Remove(Dotare);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

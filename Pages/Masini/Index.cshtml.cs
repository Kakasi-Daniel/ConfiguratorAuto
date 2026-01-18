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
    public class IndexModel : PageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;
        public string ModelSort { get; set; }
        public string AnSort { get; set; }
        public string CurrentFilter { get; set; }

        public IndexModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        public IList<Masina> Masina { get;set; } = default!;

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
            ModelSort = String.IsNullOrEmpty(sortOrder) ? "model_desc" : "";
            AnSort = sortOrder == "An" ? "an_desc" : "An";

            CurrentFilter = searchString;

            IQueryable<Masina> masiniIQ = _context.Masina
                .Include(m => m.Marca)
                .Include(m => m.Client)
                .Include(m => m.MasinaDotari)
                .ThenInclude(md => md.Dotare); 

            if (!String.IsNullOrEmpty(searchString))
            {
                masiniIQ = masiniIQ.Where(s => s.Model.Contains(searchString)
                                           || s.Marca.Nume.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "model_desc":
                    masiniIQ = masiniIQ.OrderByDescending(s => s.Model);
                    break;
                case "An":
                    masiniIQ = masiniIQ.OrderBy(s => s.AnulFabricarii);
                    break;
                case "an_desc":
                    masiniIQ = masiniIQ.OrderByDescending(s => s.AnulFabricarii);
                    break;
                default:
                    masiniIQ = masiniIQ.OrderBy(s => s.Model); 
                    break;
            }

            Masina = await masiniIQ.AsNoTracking().ToListAsync();
        }
    }
}

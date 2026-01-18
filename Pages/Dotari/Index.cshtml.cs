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
    public class IndexModel : PageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public IndexModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        public IList<Dotare> Dotare { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Dotare = await _context.Dotare.ToListAsync();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ConfiguratorAuto.Data;
using ConfiguratorAuto.Models;

namespace ConfiguratorAuto.Pages.Marci
{
    public class IndexModel : PageModel
    {
        private readonly ConfiguratorAuto.Data.ConfiguratorAutoContext _context;

        public IndexModel(ConfiguratorAuto.Data.ConfiguratorAutoContext context)
        {
            _context = context;
        }

        public IList<Marca> Marca { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Marca = await _context.Marca.ToListAsync();
        }
    }
}

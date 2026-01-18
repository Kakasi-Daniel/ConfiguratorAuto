using Microsoft.AspNetCore.Mvc.RazorPages;
using ConfiguratorAuto.Data;

namespace ConfiguratorAuto.Models
{
    public class MasinaDotariPageModel : PageModel
    {
        public List<AssignedDotareData> AssignedDotareDataList;

        public void PopulateAssignedDotareData(ConfiguratorAutoContext context, Masina masina)
        {
            var allDotari = context.Dotare;
            var masinaDotari = new HashSet<int>(
                masina.MasinaDotari.Select(c => c.DotareID));

            AssignedDotareDataList = new List<AssignedDotareData>();
            foreach (var dotare in allDotari)
            {
                AssignedDotareDataList.Add(new AssignedDotareData
                {
                    DotareID = dotare.ID,
                    Nume = dotare.Nume,
                    Assigned = masinaDotari.Contains(dotare.ID)
                });
            }
        }

        public void UpdateMasinaDotari(ConfiguratorAutoContext context, string[] selectedDotari, Masina masinaToUpdate)
        {
            if (selectedDotari == null)
            {
                masinaToUpdate.MasinaDotari = new List<MasinaDotare>();
                return;
            }

            var selectedDotariHS = new HashSet<string>(selectedDotari);
            var masinaDotari = new HashSet<int>(masinaToUpdate.MasinaDotari.Select(c => c.Dotare.ID));

            foreach (var dotare in context.Dotare)
            {
                if (selectedDotariHS.Contains(dotare.ID.ToString()))
                {
                    if (!masinaDotari.Contains(dotare.ID))
                    {
                        masinaToUpdate.MasinaDotari.Add(new MasinaDotare
                        {
                            MasinaID = masinaToUpdate.ID,
                            DotareID = dotare.ID
                        });
                    }
                }
                else
                {
                    if (masinaDotari.Contains(dotare.ID))
                    {
                        MasinaDotare dotareToRemove = masinaToUpdate.MasinaDotari
                            .SingleOrDefault(i => i.DotareID == dotare.ID);
                        context.Remove(dotareToRemove);
                    }
                }
            }
        }
    }
}
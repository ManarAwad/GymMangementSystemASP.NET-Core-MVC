using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.DAL.Data.Models;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlansAsync (CancellationToken ct = default);
        public Task<PlanViewModel?> GetPlanByIdAsync (int PlanId , CancellationToken ct = default);
        public Task<UpdatePlanViewModel?> GetPlanToUpdateAsync (int PlanId , CancellationToken ct = default);
        public Task<bool> ToggleActivationAsync (int PlanId , CancellationToken ct = default);
        public Task<bool> UpdatePlanAsync (int id , UpdatePlanViewModel model , CancellationToken ct = default);
    }
}

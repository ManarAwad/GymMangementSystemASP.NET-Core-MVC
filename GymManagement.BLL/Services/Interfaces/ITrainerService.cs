using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.BLL.ViewModels.MemberViewModels;
using GymManagement.BLL.ViewModels.TrainerViewModels;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        public Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);
        public Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default);
        public Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        public Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model , CancellationToken ct = default);
        public Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.AnalyticsViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<AnalyticsViewModel> GetDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var upcomingSessions = await unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate > now);
            var ongoingSessions = await unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate <= now && s.EndDate >= now);
            var completedSessions = await unitOfWork.GetRepository<Session>().CountAsync(s => s.EndDate < now);

            var totalMembers = await unitOfWork.GetRepository<Member>().CountAsync(ct : ct);

            var totalTrainers = await unitOfWork.GetRepository<Trainer>().CountAsync(ct : ct);

            var activeMember = await unitOfWork.GetRepository<MemberShip>().CountAsync(x => x.EndDate > now , ct);

            return new AnalyticsViewModel
            {
                TotalMembers = totalMembers,
                ActiveMembers = activeMember,
                CompletedSession = completedSessions,
                OngoingSession = ongoingSessions,
                UpcomingSession = upcomingSessions,
                TotalTrainers = totalTrainers,
            };
        }
    }
}

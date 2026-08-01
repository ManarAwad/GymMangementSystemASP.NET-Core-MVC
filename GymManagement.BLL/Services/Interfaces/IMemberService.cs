using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.BLL.ViewModels.MemberViewModels;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        public Task<MemberViewModel?> GetMemberDetailsByIdAsync(int MemberId, CancellationToken ct = default);
        public Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default);
        public Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default);
        public Task<bool> UpdateMemberDetailsAsync (int id , MemberToUpdateViewModel model , CancellationToken ct = default);
        public Task<bool> RemoveMemberAsync (int memberId , CancellationToken ct = default);
    }
}

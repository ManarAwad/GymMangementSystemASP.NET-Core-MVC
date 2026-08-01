using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagement.BLL.Services.Attachment;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IAttachmentService attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper , IAttachmentService attachmentService)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.attachmentService = attachmentService;
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            //Check Email
            var emailExist = await unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email, ct);

            //Check Phone
            var phoneExist = await unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone, ct);

            // If Email Or Phone Exist Return False
            if (emailExist || phoneExist) return false;

            // Upload Photo
            var storedPhotoName = await attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPhoto");
            if (string.IsNullOrWhiteSpace(storedPhotoName)) return false;

            // Else Return True And Add Member
            var member = mapper.Map<Member>(model);
            member.Photo = storedPhotoName;

            //var member = new Member()
            //{
            //    Name = model.Name,
            //    Email = model.Email,
            //    Phone = model.Phone,
            //    Gender = model.Gender,
            //    DateOfBirth = model.DateOfBirth,
            //    Address = new Address()
            //    {
            //        BuildingNumber = model.BuildingNumber,
            //        City = model.City,
            //        Street = model.Street,
            //    },
            //    HealthRecord = new HealthRecord()
            //    {
            //        BloodType = model.HealthRecordViewModel.BloodType,
            //        Weight = model.HealthRecordViewModel.Weight,
            //        Height = model.HealthRecordViewModel.Height,
            //        Note = model.HealthRecordViewModel.Note,
            //    }
            //};

            //var result = await memberRepository.AddAsync(member);
            unitOfWork.GetRepository<Member>().Add(member); // Add Locl
            var result = await unitOfWork.SeveChangesAsync(ct);
            if (result > 0)
                return true;
            else
            {
                // Delete Upload Photo
                attachmentService.Delete(storedPhotoName , "MembersPhoto");
                return false;
            }
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) return [];
            var membersViewModel = mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return membersViewModel;
        }

        public async Task<MemberViewModel?> GetMemberDetailsByIdAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(MemberId, ct);
            if (member == null) return null;
            var model = mapper.Map<Member , MemberViewModel>(member);
            //var model = new MemberViewModel()
            //{
            //    Name = member.Name,
            //    Phone = member.Phone,
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Gender = member.Gender.ToString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            //};

            var activeMembership = await unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(ms => ms.MemberId == MemberId && ms.EndDate > DateTime.Now);
            if (activeMembership is not null)
            {
                var activePlan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(activeMembership.PlanId, ct);
                model.PlanName = activePlan?.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                model.MembershipEndtDate = activeMembership.EndDate.ToShortDateString();
            }
            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default)
        {
            var record = await unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(r => r.MemberId == MemberId, false, ct: ct);
            if (record == null) return null;
            else
                return mapper.Map<HealthRecord , HealthRecordViewModel>(record);
        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(MemberId, ct);
            if (member == null) return null;
            else
                return mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return false;

            var hasFutureBookings = await unitOfWork.GetRepository<Booking>().AnyAsync(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now, ct);
            if (hasFutureBookings) return false;

            unitOfWork.GetRepository<Member>().Delete(member); // Delete Local
            var result = await unitOfWork.SeveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null) return false;

            var EmailExists = await unitOfWork.GetRepository<Member>().AnyAsync(e => e.Email == model.Email && e.Id != id);
            var phoneExists = await unitOfWork.GetRepository<Member>().AnyAsync(ph => ph.Email == model.Email && ph.Id != id);
            if (EmailExists || phoneExists) return false;

            mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            unitOfWork.GetRepository<Member>().Update(member);
            var result = await unitOfWork.SeveChangesAsync(ct);
            return result > 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Enums;
using GymManagement.DAL.Repositories.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("EndDate Must Be After StartDate");
            if (model.StartDate <= DateTime.Now) return Result.Validation("StartDate Must Be In The Future");

            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity Must Be Between 1 and 25");

            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (category is null) return Result.NotFound("Category Not Found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Can Not Create This Session To This Trainer");

            var session = mapper.Map<CreateSessionViewModel, Session>(model);

            unitOfWork.GetRepository<Session>().Add(session);
            var result = await unitOfWork.SeveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Session");
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessionRepo = unitOfWork.SessionRepository;
            var sessions = await unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory(ct);

            if (sessions == null || !sessions.Any()) return null;

            var mappedSessions = sessions.Select(s => new SessionViewModel()
            {
                Id = s.Id,
                Capacity = s.Capacity,
                CategoryName = s.Category.CategoryName,
                TrainerName = s.Trainer.Name,
                Description = s.Description,
                EndDate = s.EndDate,
                StartDate = s.StartDate,
            });

            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await sessionRepo.GetCountOfBookedSlotsAsync(session.Id, ct);
            }

            return mappedSessions;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var result = await unitOfWork.GetRepository<Category>().GetAllAsync(ct: ct);
                return mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository.GetSessionByIdWithTrainerAndCategory(sessionId, ct);

            if (session == null)
                return Result<SessionViewModel>.NotFound("Session Not Found");
            else
            { 
                var mappedSession = mapper.Map<Session , SessionViewModel>(session);
                mappedSession.AvailableSlots = mappedSession.Capacity - 
                                                  await unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
                return Result<SessionViewModel>.OK(mappedSession);
            }
        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var result = await unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return Result<UpdateSessionViewModel>.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result<UpdateSessionViewModel>.Fail("Can Not Update Session That Has Already Started");

            var bookingCount = await unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookingCount > 0)
                return Result<UpdateSessionViewModel>.Fail("Can Not Update Session That Has Already Has Bookings");

            var mappedSession = mapper.Map<Session , UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.OK(mappedSession);
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository.GetByIdAsync(id, ct);
            if (session == null)
                return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Can Not Edit Session That Has Already Started");

            if (model.StartDate <= model.EndDate)
                return Result.Validation("End Date Must Be After Start Date");

            var BookedCount = await unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id);
            if (BookedCount > 0)
                return Result.Fail("Can Not Update Session That Has Already Has Bookings");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start Date Must Be In The Future");

            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);

            var isValid = Enum.TryParse<Specialty>(category?.CategoryName, true, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Can Not Create This Session To This Trainer");

            mapper.Map(model, session);

            session.UpdatedAt = DateTime.Now;

            unitOfWork.SessionRepository.Update(session);

            var result = await unitOfWork.SeveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Session");
        }

        public async Task<Result> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository.GetByIdAsync(sessionId , ct);
            if (session == null) return Result.NotFound("Sessio Is Not Found");

            if (session.EndDate >= DateTime.Now)
                return Result.Fail("Can Not Delete Session That Has Not Ended Yat");

            var BookedCount = await unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (BookedCount > 0)
                return Result.Fail("Can Not Delete Session That Has Bookings");

            unitOfWork.SessionRepository.Delete(session);
            var result = await unitOfWork.SeveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Delete Session");
        }
    }
}

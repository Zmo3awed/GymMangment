using AutoMapper;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Session;

namespace GymMangment.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepositry _repo;
        private readonly ITrainerRepositry _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepositry repo, ITrainerRepositry trainerRepo, IMapper mapper)
        {
            _repo = repo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateSessionAsync(SessionCreationViewModel model, CancellationToken ct)
        {
            var now = DateTime.Now;
            if (model == null) return false;
            if (model.Capacity > 25 || model.Capacity < 1) return false;
            if (model.StartDate < now || model.EndDate < model.StartDate) return false;
            if (!await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct)) return false;
            if (await _repo.AnyAsync(m => m.Id == model.Id, ct)) return false;
            if (await _repo.AnyAsync(s => s.TrainerId == model.TrainerId
                && s.StartDate < model.EndDate && s.EndDate > model.StartDate, ct)) return false;


            var entity = new Session()
            {
                Descripcion = model.Description,
                Capacity = model.Capacity,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TrainerId = model.TrainerId,
                CreatedAt = now,
            };
            return await _repo.SaveCreationAsync(entity, ct) > 0;
        }

        public async Task<SessionIndexViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct)
        {
            var now = DateTime.Now;
            // الجلسة تتمسح لو لسه ما بدأتش أو خلصت
            var session = await _repo.FirstOrDeafultAsync(x => x.Id == id && (x.StartDate > now || x.EndDate < now), ct);
            if (session == null) return null;

            var trainer = await _trainerRepo.FirstOrDeafultAsync(x => x.Id == session.TrainerId, ct);

            var model = new SessionIndexViewModel()
            {
                Id = session.Id,
                Description = session.Descripcion,
                EndDate = session.EndDate,
                StartDate = session.StartDate,
                Capacity = session.Capacity,
                TrainerName = trainer?.Name ?? "No Trainer"
            };
            return model;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct)
        {
            var now = DateTime.Now;
            var session = await _repo.FirstOrDeafultAsync(x => x.Id == id && (x.StartDate > now || x.EndDate < now), ct, true);
            if (session == null) return false;

            return await _repo.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<SessionIndexViewModel>> GetAllSessionsAsync(CancellationToken ct)
        {
            var sessions = await _repo.GetAllSessionsWithTrainersAsync(ct);
            var model = _mapper.Map<IEnumerable<SessionIndexViewModel>>(sessions);
            return model;
        }

        public async Task<SessionIndexViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct)
        {
            var sessions = await GetAllSessionsAsync(ct);
            return sessions.FirstOrDefault(s => s.Id == id);

        }


        public async Task<SessionEditViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct)
        {
            var now = DateTime.Now;
            var session = await _repo.FirstOrDeafultAsync(s => s.Id == id && s.StartDate > now, ct);
            if (session == null) return null;
            var model = new SessionEditViewModel()
            {
                Id = id,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Description = session.Descripcion,
                TrainerId = session.TrainerId,
            };

            return model;

        }

        public async Task<IEnumerable<Trainer>> TrainerList(CancellationToken ct)
        {
            var result = await _trainerRepo.GetAllAsync(ct);
            return result;
        }

        public async Task<bool> UpdateSessionAsync(SessionEditViewModel model, CancellationToken ct)
        {
            var now = DateTime.Now;
            if (model.StartDate <= now) return false;
            if (model.EndDate < model.StartDate) return false;
            if (!await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct)) return false;

            var session = await _repo.FirstOrDeafultAsync(m => m.Id == model.Id && m.StartDate > now && m.EndDate > m.StartDate, ct, true);
            if (session == null) return false;
            if (await _repo.AnyAsync(s => s.Id != model.Id && s.TrainerId == model.TrainerId
                && s.StartDate < model.EndDate && s.EndDate > model.StartDate, ct)) return false;

            session.EndDate = model.EndDate;
            session.StartDate = model.StartDate;
            session.TrainerId = model.TrainerId;
            session.Descripcion = model.Description;
            session.UpdatedAt = now;

            return await _repo.SaveEditedChangesAsync(ct) > 0;


        }


    }
}

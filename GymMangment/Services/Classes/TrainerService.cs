using AutoMapper;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Trainer;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GymMangment.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepositry _repo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepositry repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerBasicViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var Trainers = await _repo.GetAllAsync(ct);
            var model = _mapper.Map<IEnumerable<TrainerBasicViewModel>>(Trainers);
            return model;
        }
        private async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct, bool Tracked = false)
        {
            var entity = await _repo.FirstOrDeafultAsync(m => m.Id == id, ct: ct, Tracked);
            return entity;
        }
        public async Task<DetailsTrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct)
        {
            var entity = await GetTrainerByIdAsync(id, ct: ct);
            var model = _mapper.Map<DetailsTrainerViewModel>(entity);
            return model;
        }

        public async Task<EditTrainerViewModel?> GetTrainerForEditAsync(int id, CancellationToken ct)
        {
            var entity = await GetTrainerByIdAsync(id, ct: ct);
            var model = _mapper.Map<EditTrainerViewModel>(entity);
            return model;
        }

        public async Task<bool> UpdateTrainerAsync(EditTrainerViewModel model, CancellationToken ct)
        {
            if (model == null) return false;
            var entity = await GetTrainerByIdAsync(model.Id, ct, true);
            if (entity == null) return false;
            if (await _repo.AnyAsync(m => m.Email == model.Email && m.Id != model.Id, ct)) return false;
            if (await _repo.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id, ct)) return false;
            _mapper.Map(model, entity);
            return await _repo.SaveEditedChangesAsync(ct) > 0;

        }
        public async Task<bool> SaveTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {

            if (model == null) return false;
            var entity = _mapper.Map<Trainer>(model);
            if (await _repo.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _repo.AnyAsync(m => m.Phone == model.Phone, ct)) return false;
            entity.CreatedAt = DateTime.Now;
            entity.HireDate = DateTime.Now;

            return await _repo.SaveCreationAsync(entity, ct) > 0;
        }

        public async Task<TrainerBasicViewModel> GetTrainerForDelet(int id, CancellationToken ct)
        {
            var hasSession = await _repo.AnySessionAsync(id, ct);
            if (hasSession)
            {
                return null;
            }
            var entity = await GetTrainerByIdAsync(id, ct: ct);

            return _mapper.Map<TrainerBasicViewModel>(entity);
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct)
        {
            var hasSession = await _repo.AnySessionAsync(id, ct);
            if (hasSession)
            {
                return false;
            }
            var entity = await GetTrainerByIdAsync(id, ct: ct, true);
            if (entity == null) return false;
            return await _repo.DeleteAsync(entity, ct) > 0;


        }
    }

}




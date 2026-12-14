using AutoMapper;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.Repository.IRepositry;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Membership;

namespace GymMangment.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepositry _repo;
        private readonly IMemberRepositry _memberRepo;
        private readonly IPlanRepositry _planRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepositry repo, IMemberRepositry memberRepo, IPlanRepositry planRepo, IMapper mapper)
        {
            _repo = repo;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct)
        {
            var now = DateTime.Now.Date;
            var membership = await _repo.FirstOrDeafultAsync(m => m.Id == membershipId, ct, true);
            if (membership == null) return false;

            if (membership.StartDate.Date > now)
            {
                return await _repo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                if (membership.EndDate.Date > now)
                {
                    membership.EndDate = now;
                    membership.UpdatedAt = now;
                    return await _repo.SaveEditedChangesAsync(ct) > 0;
                }
                return false;
            }

        }

        public async Task<bool> CreateMembershipAsync(MembershipCreationViewModel model, CancellationToken ct)
        {
            if (!await _memberRepo.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;
            var plan = await _planRepo.GetPlanByIdAsync(model.PlanId, ct);
            var now = DateTime.Now.Date;
            if (plan == null || !plan.IsActive)
                return false;
            var lastEndDate = await _repo.GetLastEndDateMembership(model.MemberId, now, ct);
            var startdate = model.StartDate ?? now;
            if (startdate.Date < now.Date)
                return false;
            if (lastEndDate.HasValue)
            {
                if (startdate.Date < lastEndDate.Value.Date)
                {
                    startdate = lastEndDate == null ? DateTime.Now.Date : (DateTime)lastEndDate;

                }
            }


            var Entity = new MemberShip
            {
                MemberId = model.MemberId,
                planId = plan.Id,
                StartDate = startdate,
                EndDate = startdate.AddDays(plan.DurationDays),
                CreatedAt = now,
            };
            return await _repo.SaveCreationAsync(Entity, ct) > 0;

        }

        public async Task<IEnumerable<MembershipsIndexViewModel?>> GetAllMembershipsAsync(CancellationToken ct)
        {
            var membership = await _repo.GetAllMembershipsAsync(ct);
            var today = DateTime.Now.Date;
            var model = membership?.Select(x => new MembershipsIndexViewModel()
            {
                MemberId = x.MemberId,
                MemberName = x.Member.Name,
                PlanName = x.Plan.Name,
                StartDate = DateOnly.FromDateTime(x.StartDate),
                EndDate = DateOnly.FromDateTime(x.EndDate),
                Id = x.Id,
                Status = x.StartDate.Date > today ? "Upcoming" : (x.EndDate.Date > today && x.StartDate.Date <= today ? "Active" : "Expired"),
                RemainingDays = Math.Max(0, (x.EndDate - today).Days)
            });
            return model!;
        }

        public async Task<IEnumerable<MemberListViewModel?>> GetAllowMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            var model = _mapper.Map<IEnumerable<MemberListViewModel>>(members);
            return model!;

        }

        public async Task<IEnumerable<PlanListViewModel?>> GetAllowPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllPlansAsync(ct);
            plans = plans.Where(p => p.IsActive);
            var model = _mapper.Map<IEnumerable<PlanListViewModel>>(plans);
            return model!;
        }

    }
}

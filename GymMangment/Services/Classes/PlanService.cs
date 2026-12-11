using AutoMapper;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.Repository.IRepositry;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using System.Security.Policy;

namespace GymMangment.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositry _Repo;
        private readonly IMembershipRepositry _MemberRepo;
        private readonly IMapper _mapper;

        private async Task<bool> HashMembership(int id, CancellationToken ct)
        {
            return await _MemberRepo.HasAnyMembershipAsync(p => p.planId == id && p.EndDate > DateTime.Now, ct);

        }

        public PlanService(IPlanRepositry Repo, IMembershipRepositry MemberRepo, IMapper mapper)
        {
            _Repo = Repo;
            _MemberRepo = MemberRepo;
            _mapper = mapper;
        }


        public async Task<IEnumerable<PlanViewModel>> GetPlansAsync(CancellationToken ct)
        {
            //Model it Self
            var plans = await _Repo.GetAllPlansAsync(ct);

            //Convert To View Model
            var ViewModel = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

            return ViewModel;

        }


        public async Task<EditPlanViewModel> GetPlanByIdToEditAsync(int id, CancellationToken ct)
        {
            var plan = await _Repo.GetPlanByIdAsync(id, ct);
            // Check if plan is Active 
            if (plan == null || !plan.IsActive || await HashMembership(id, ct))
            {
                return null!;
            }
            else
            {
                var ViewModel = _mapper.Map<EditPlanViewModel>(plan);
                return ViewModel;

            }


        }



        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel model, CancellationToken ct)
        {


            var plan = await _Repo.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive || await HashMembership(id, ct))
            {
                return false;
            }
            _mapper.Map<EditPlanViewModel, Plan>(model, plan);
            plan.UpdatedAt = DateTime.Now;

            return await _Repo.SaveChangesAtPlanAsync(ct) > 0;


        }



        public async Task<bool> UpdateToggelStatusAsync(int id, CancellationToken ct)
        {
            //1] get the plan 
            var plan = await _Repo.GetPlanByIdAsync(id, ct);

            //2] check if Active or not 
            //3] check if has any membership if she is active

            if (plan == null || (plan.IsActive && await HashMembership(id, ct)))
                return false;
            //4] if dose not have membership and active allow to diactivate it

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            //5] save changes in db 
            //6] return 
            return await _Repo.SaveChangesAtPlanAsync(ct) > 0;
        }
    }
}
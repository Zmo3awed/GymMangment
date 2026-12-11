using GymMangment.Entityes;
using GymMangment.Repository.Classes;
using GymMangment.Repository.Interfaces;
using GymMangment.Repository.IRepositry;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Home;

namespace GymMangment.Services.Classes
{
    public class HomeService : IHomeService
    {
        private readonly IGenaricRepositry<Member> _member;
        private readonly IGenaricRepositry<Trainer> _trainer;
        private readonly IGenaricRepositry<Session> _session;
        private readonly IGenaricRepositry<MemberShip> _membership;
        private readonly IPlanRepositry _plan;

        public HomeService(IGenaricRepositry<Member> member
            , IGenaricRepositry<Trainer> trainer, IGenaricRepositry<Session> session
            , IGenaricRepositry<MemberShip> membership, IPlanRepositry plan)
        {
            _member = member;
            _trainer = trainer;
            _session = session;
            _membership = membership;
            _plan = plan;
        }
        public async Task<HomeIndexViewModel> GetDashBord(CancellationToken ct)
        {
            var now = DateTime.Now;
            var totalMembers = await _member.CountAsync(ct);
            var totalTrainers = await _trainer.CountAsync(ct);
            var Plans = await _plan.GetAllPlansAsync(ct);
            var ActivePlans = Plans.Count(p => p.IsActive);
            var UpcomingSessions = await _session.CountAsync(ct, s => s.StartDate > now);
            var ongoningSessions = await _session.CountAsync(ct, s => s.EndDate > now && s.StartDate <= now);
            var CompleteSessions = await _session.CountAsync(ct, s => s.EndDate < now);
            var ActiveMemberships = await _membership.CountAsync(ct, m => m.StartDate <= now && m.EndDate > now);
            var model = new HomeIndexViewModel()
            {
                CompletedSessions = CompleteSessions,
                ActiveMembers = ActiveMemberships,
                UpcomingSessions = UpcomingSessions,
                OngoingSessions = ongoningSessions,
                TotalTrainers = totalTrainers,
                ActivePlans = ActivePlans,
                TotalMembers = totalMembers,
            };
            return model;
        }
    }



}
using AutoMapper;
using AutoMapper.Execution;
using GymMangment.Entityes;
using GymMangment.ViewModels.Member;
using GymMangment.ViewModels.Membership;
using GymMangment.ViewModels.Plan;
using GymMangment.ViewModels.Session;
using GymMangment.ViewModels.Trainer;
using Microsoft.EntityFrameworkCore.Design;

namespace GymMangment.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            MemberMapping();
            MembrDetailsMapping();
            PlanMapping();
            EditPlanMapping();
            CreateMemberMapping();
            EditMemberMapping();
            TrainerMapping();
            MemberShipsMapping();
            SessionMapping();

        }

        private void MemberMapping()
        {
            CreateMap<Entityes.Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                options => options.MapFrom(src => src.Gender.ToString()));


        }





        private void MembrDetailsMapping()
        {
            CreateMap<Entityes.Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                options => options.MapFrom(src => $"{src.Address.Building} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.MembershipStartDate,
                o => o.MapFrom(src => src.MemberSupscription.Any() ? src.MemberSupscription.FirstOrDefault()!.StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                o => o.MapFrom(src => src.MemberSupscription.Any() ? src.MemberSupscription.FirstOrDefault()!.EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.PlanName,
                o => o.MapFrom(src => src.MemberSupscription.Select(p => p.Plan.Name).FirstOrDefault() != null ? src.MemberSupscription.FirstOrDefault()!.Plan.Name : null))
                .ForMember(dest => dest.MembershipStatus, option => option.Ignore());

        }

        private void PlanMapping()
        {
            CreateMap<Plan, PlanViewModel>();
        }

        private void EditPlanMapping()
        {
            CreateMap<Plan, EditPlanViewModel>()
              .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Name)).ReverseMap()
              .ForMember(dest => dest.Id, opt => opt.Ignore())
              .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
              .ForMember(dest => dest.IsActive, opt => opt.Ignore());
        }

        private void CreateMemberMapping()
        {
            CreateMap<CreateMemberViewModel, Entityes.Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    Street = src.Street,
                    City = src.City,
                    Building = src.BuildingNumber
                }));



        }
        private void EditMemberMapping()
        {
            CreateMap<Entityes.Member, MemberEditViewModel>()
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.Building));

            CreateMap<MemberEditViewModel, Entityes.Member>()
                .ForMember(dest => dest.Name, o => o.Ignore())
                .AfterMap((src, dest) =>
                {

                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.Address.Building = src.BuildingNumber;
                    dest.UpdatedAt = DateTime.Now;
                });





        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerBasicViewModel>()
                .ForMember(dest => dest.Specialization,
                o => o.MapFrom(src => src.Speciality.ToString()))
                .ForMember(dest => dest.Address, o => o.MapFrom(src => $"{src.Address.Building} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
               .ForMember(dest=>dest.Speciality ,o=>o.MapFrom(src=>src.Specialties))
               .ForMember(dest => dest.Address, o => o.MapFrom(src => new Address
               {
                   Building = src.BuildingNumber,
                   City = src.City,
                   Street = src.Street,

               }));
            CreateMap<Trainer, DetailsTrainerViewModel>()
                .ForMember(dest => dest.Specialization,
                o => o.MapFrom(src => src.Speciality.ToString()))
                .ForMember(dest => dest.Address, o => o.MapFrom(src => $"{src.Address.Building} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.HireDate, o => o.MapFrom(src => DateOnly.FromDateTime(src.HireDate)))
                .ForMember(des => des.Gender, o => o.MapFrom(src => src.Gender.ToString()));


            CreateMap<Trainer, EditTrainerViewModel>()
                .ForMember(dest=>dest.Specialties ,o=>o.MapFrom(src=>src.Speciality))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.Building));

            CreateMap<EditTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Speciality, o => o.MapFrom(src => src.Specialties))
                .AfterMap((src, dest) =>
                {
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.Address.Building = src.BuildingNumber;
                    dest.UpdatedAt = DateTime.Now;

                });





        }


        private void MemberShipsMapping() 
        {

            CreateMap<Entityes.Member, MemberListViewModel>();
            CreateMap<Plan, PlanListViewModel>();

        }
        private void SessionMapping()
        {
            CreateMap<Session, SessionIndexViewModel>()
                .ForMember(d => d.TrainerName, o => o.MapFrom(src=>src.Trainer.Name));
        }
    }
}

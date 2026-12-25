using AutoMapper;
using GymSystemManagement.Entitys;
using GymSystemManagement.Enums;
using GymSystemManagement.ViewModel.MemberModel;
using GymSystemManagement.ViewModel.PlanModel;
using GymSystemManagement.ViewModel.TrainerModel;

namespace GymSystemManagement.Profils
{
    public class MapperProfils : Profile
    {
        public MapperProfils()
        {
            MapMember();
            MapTrainer();
            #region Plan
            #region Plan
            CreateMap<Plan, PlanViewModel>();
            #endregion

            #region UpDatePlan
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());
        }
            #endregion
            #endregion
        private void MapMember()
        {
            #region Member

            #region Member
            CreateMap<Member, MemberViewModel>();
            #endregion

            #region MemberDetails

            CreateMap<Member, MemberDetailsViewModel>()
                    .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(sou => $"[{sou.Address.Building}]-[{sou.Address.Street}]-[{sou.Address.City}]"))
                    .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(sou => sou.DateOfBirth.ToShortDateString()))
                    .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(sou => sou.Membersubscriptions.Select(m => m.Plan.Name).FirstOrDefault()))
                    .ForMember(dest => dest.MemberPlanStartDate,
                    opt => opt.MapFrom(sou => sou.Membersubscriptions.Any() ?
                    sou.Membersubscriptions.First().StartDate.ToShortDateString() : null))
                    .ForMember(dest => dest.MemberPlanEndDate,
                    opt => opt.MapFrom(sou => sou.Membersubscriptions.Any() ?
                    sou.Membersubscriptions.First().EndDate.ToShortDateString() : null))
                    .ForMember(dest => dest.MemberPlanStates,
                    opt => opt.MapFrom(sou => sou.Membersubscriptions.Any() ? sou.Membersubscriptions.First().Status : null));
            #endregion

            #region MemberCreate
            CreateMap<MemberCreateViewModel, Member>().ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(sou => sou.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(sou => new Address()
                {
                    City = sou.City,
                    Building = sou.BuildingNumber,
                    Street = sou.Street,
                }));
            ;

            #endregion

            #region Update
            //Get
            CreateMap<Member, MemberUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(sou => sou.Address.Building))
                .ForMember(dest => dest.City, opt => opt.MapFrom(sou => sou.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(sou => sou.Address.Street));
            //Post
            CreateMap<MemberUpdateViewModel, Member>()
                .AfterMap((sou, dest) => 
                {
                    dest.Address.Street = sou.Street;
                    dest.Address.City = sou.City;
                    dest.Address.Building = sou.BuildingNumber;
                });
            #endregion
            #endregion


        }
        private void MapTrainer()
        {
            #region Trainer

            #region Trainer
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(sou => sou.Specialitys))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(sou => $"{sou.Address.Building}-{sou.Address.Street}-{sou.Address.City}"));
            #endregion

            #region Trainer_Create
            CreateMap<TrainerCreateViewModel, Trainer>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(sou => sou.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Specialitys, opt => opt.MapFrom(sou => sou.Specialties))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(sou => new Address()
                {
                    City = sou.City,
                    Building = sou.BuildingNumber,
                    Street = sou.Street,
                }));
            ;

            #endregion


            #region Trainer_Details

            CreateMap<Trainer, TrainerDetailsViewModel>()
                    .ForMember(dest => dest.Address, opt => opt.MapFrom(sou => $"{sou.Address.Building}-{sou.Address.Street}-{sou.Address.City}"))
                    .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(sou => sou.DateOfBirth.ToShortDateString()))
                    .ForMember(dest => dest.HireDate, opt => opt.MapFrom(sou => sou.HireDate.ToShortDateString()))
                    .ForMember(dest => dest.Specialties, opt => opt.MapFrom(sou => sou.Specialitys));
            #endregion


            #region Trainer_Update
            //Get
            CreateMap<Trainer, TrainerUpdateViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(sou => sou.Specialitys))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(sou => sou.Address.Building))
                .ForMember(dest => dest.City, opt => opt.MapFrom(sou => sou.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(sou => sou.Address.Street));
            //Post
            CreateMap<TrainerUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Specialitys, opt => opt.MapFrom(sou => sou.Specialties))
                .AfterMap((sou, dest) =>
                {
                    dest.Address.Street = sou.Street;
                    dest.Address.City = sou.City;
                    dest.Address.Building = sou.BuildingNumber;
                });
            #endregion
            #endregion
        }




    }
}

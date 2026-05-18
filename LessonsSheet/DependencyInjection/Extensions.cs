using AutoMapper;
using LessonsSheet.Context.Interfaces;
using LessonsSheet.Context.SQLite;
using LessonsSheet.Dto;
using LessonsSheet.Dto.DataViewDto;
using LessonsSheet.Dto.StorageDtos;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using LessonsSheet.Entities.Storage;
using LessonsSheet.Settings;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.SiteContext.Interfaces;
using LessonsSheet.SiteContext.PostgreSQL;
using LessonsSheet.View.ModalWindows;
using LessonsSheet.ViewModel.ModalWindows.Service;
using LessonsSheet.Workers;
using LessonsSheet.Workers.Interfaces;
using Unity;

namespace LessonsSheet.DependencyInjection
{
    /// <summary>
    /// Extension methods for dependency injection
    /// </summary>
    public static class Extensions
    {
        #region Container setup

        /// <summary>
        /// Base settings for Unity DI container
        /// </summary>
        /// <param name="container"></param>
        public static void ContainerSetup(this IUnityContainer container)
        {
            RegisterTypes(container);
            RegisterMapper(container);
        }

        private static void RegisterTypes(IUnityContainer container)
        {
            // Warning !! Lifetime settings may be needed. Check it out
            container.RegisterType<ISettingsManager, JsonSettingsManager>(TypeLifetime.Singleton);
            container.RegisterType<IContext, SQLiteContext>(TypeLifetime.Scoped);
            container.RegisterType<IContextFactory, SQLiteContextFactory>(TypeLifetime.Scoped);
            container.RegisterType<ISiteContextFactory, PostgreSQLContextFactory>(TypeLifetime.Scoped);

            container.RegisterType<IConstructorWorker, ConstructorWorker>(TypeLifetime.Scoped);
            container.RegisterType<IDataEditorWorker, DataEditorWorker>(TypeLifetime.Scoped);
            container.RegisterType<IDataExtractionWorker, DataExtractionWorker>(TypeLifetime.Scoped);
            container.RegisterType<ISheetLoader, SheetLoader>(TypeLifetime.Scoped);
            container.RegisterType<ISiteWorker, SiteWorker>(TypeLifetime.Scoped);

            container.RegisterSingleton<IModalWindowService, ModalWindowService>();
        }

        private static void RegisterMapper(IUnityContainer container)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.DictionaryToViewMapping();
                cfg.StorageDataMapping();
                cfg.EditDataMapping();
            });
            container.RegisterInstance<IMapper>(config.CreateMapper());
        }

        private static void DictionaryToViewMapping(this IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Group, GroupViewDto>();
            cfg.CreateMap<Discipline, DisciplineViewDto>();
            cfg.CreateMap<Teacher, TeacherViewDto>();
            cfg.CreateMap<Cabinet, CabinetViewDto>();
        }

        private static void StorageDataMapping(this IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Sheet, SheetInfoDto>()/*.ForMember(dest=>dest.Id, opt=>opt.MapFrom(src=>src.Id))*/;
            cfg.CreateMap<SheetInfoDto, Sheet>();

            cfg.CreateMap<LessonDto, LessonDtoCombinated>();

            //cfg.CreateMap<Replace, ReplaceDto>();
            //cfg.CreateMap<ReplaceDto, Replace>();

            //cfg.CreateMap<Cloven, ReplaceDto>();
            //cfg.CreateMap<ReplaceDto, Cloven>();

            //cfg.CreateMap<Lesson, FullLessonDataDto>();
            //cfg.CreateMap<FullLessonDataDto, Lesson>();

            //cfg.CreateMap<Cloven, FullLessonDataDto>();
            //cfg.CreateMap<FullLessonDataDto, Cloven>();
        }

        private static void EditDataMapping(this IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<FullLessonDataDto, EditLesson>()
                .ForMember(x => x.Group, opt => opt.Ignore());
            cfg.CreateMap<EditLesson, FullLessonDataDto>()
                .ForMember(x=>x.SheetId, opt=>opt.Ignore())
                .ForMember(x=>x.Group, opt=>opt.Ignore());
            cfg.CreateMap<EditReplace, ReplaceDto>();
        }
        #endregion
    }
}

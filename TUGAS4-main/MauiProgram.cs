using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;
using tugas4pvl.Data;
using tugas4pvl.Services;
using tugas4pvl.PageModels;
using tugas4pvl.Pages;

namespace tugas4pvl
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionToolkit()
                .ConfigureMauiHandlers(handlers =>
                {
#if IOS || MACCATALYST
    				handlers.AddHandler<Microsoft.Maui.Controls.CollectionView, Microsoft.Maui.Controls.Handlers.Items2.CollectionViewHandler2>();
#endif
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
                    fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
                });

#if DEBUG
    		builder.Logging.AddDebug();
    		builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            builder.Services.AddSingleton<ProjectRepository>();
            builder.Services.AddSingleton<TaskRepository>();
            builder.Services.AddSingleton<CategoryRepository>();
            builder.Services.AddSingleton<TagRepository>();
            builder.Services.AddSingleton<SeedDataService>();
            builder.Services.AddSingleton<ModalErrorHandler>();
            builder.Services.AddSingleton<MainPageModel>();
            builder.Services.AddSingleton<ProjectListPageModel>();
            builder.Services.AddSingleton<ManageMetaPageModel>();

            // Mahasiswa CRUD Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<MahasiswaRepository>();
            builder.Services.AddSingleton<MahasiswaListPageModel>();
            builder.Services.AddTransient<MahasiswaDetailPageModel>();

            // Kelas CRUD Services
            builder.Services.AddSingleton<KelasRepository>();
            builder.Services.AddSingleton<KelasListPageModel>();
            builder.Services.AddTransient<KelasDetailPageModel>();

            builder.Services.AddTransientWithShellRoute<ProjectDetailPage, ProjectDetailPageModel>("project");
            builder.Services.AddTransientWithShellRoute<TaskDetailPage, TaskDetailPageModel>("task");
            builder.Services.AddTransientWithShellRoute<MahasiswaListPage, MahasiswaListPageModel>("mahasiswa-list");
            builder.Services.AddTransientWithShellRoute<MahasiswaDetailPage, MahasiswaDetailPageModel>("mahasiswa-detail");
            builder.Services.AddTransientWithShellRoute<KelasListPage, KelasListPageModel>("kelas-list");
            builder.Services.AddTransientWithShellRoute<KelasDetailPage, KelasDetailPageModel>("kelas-detail");

            return builder.Build();
        }
    }
}

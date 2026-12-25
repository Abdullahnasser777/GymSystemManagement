using GymSystemManagement.Contexts;
using GymSystemManagement.Profils;
using GymSystemManagement.Reposiorty.Repositorys_Classes;
using GymSystemManagement.Reposiorty.Repositorys_InterFace;
using GymSystemManagement.Reposiortys.Repositorys_InterFace;
using GymSystemManagement.Repositorys.Repositorys_Classes;
using GymSystemManagement.Repositorys.Repositorys_InterFace;
using GymSystemManagement.Services.Classes;
using GymSystemManagement.Services.InterFace;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace GymSystemManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(o=> 
            {
                o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });
            #region Auto Mapping
            builder.Services.AddAutoMapper(map => map.AddProfile(new MapperProfils()));
            #endregion

            #region Repositorys
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            builder.Services.AddScoped<IMemberPlanRepository, MemberPlanRepository>();

            builder.Services.AddScoped<IMemberRepository, MemberRepository>();

            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            #endregion

            #region Services
            builder.Services.AddScoped<IPlanServices, PlanServices>();

            builder.Services.AddScoped<IMemberService, MemberService>(); 
            builder.Services.AddScoped<ITrainerServices, TrainerServices>();
            #endregion

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                //options.UseSqlServer(builder.Configuration.GetSection["ConnectionStrings":"DefaultConnection"]);
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            
            });




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
            
        }
    }
}

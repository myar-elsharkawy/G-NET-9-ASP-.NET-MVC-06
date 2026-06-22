using GymManagment.BLL.Profiles;
using GymManagment.BLL.Services.Classes;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interfaces;
using GymManagment.DAL.WebAppContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApp_MVC01.WebAppContexts;

namespace WebApp_MVC01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // here ef core will automatically create DbContext / DI
            // Register DI
            // builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            //Register service
            builder.Services.AddScoped < IMemberService , MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            // For Mapping
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));
            // add service for the db connection
            builder.Services.AddScoped(typeof(IGenericRepository<>) , typeof(GenericRepository<>));
            builder.Services.AddScoped<IAttachmentService , AttachmentService>();
           
            

            builder.Services.AddDbContext<WebAppContexts.AppDbContext>(options =>
            {
                 options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            var app = builder.Build();
            await app.MigrateAndSeedAsync();
           
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

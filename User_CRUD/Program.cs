using Microsoft.EntityFrameworkCore;
using User.Service.Repository.Implementation;
using User.Service.Repository.Interface;
using User.Model.Models.MySocialDB;
using Student_CRUD.Common;
using Serilog;

namespace Student_CRUD
{
    public class Program
    {
        public static void Main(string[] args)

        {
            var builder = WebApplication.CreateBuilder(args);
            Log.Logger = new LoggerConfiguration()
               .WriteTo.Console()
               .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
               .Enrich.FromLogContext()
               .MinimumLevel.Debug()
               .CreateLogger();

            builder.Host.UseSerilog();


            builder.Services.AddDbContext<MySocialAppDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IUserGet, UserGet>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(typeof(AutoMapperProfile));



            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.UseMiddleware<ExceptionMiddleware>();

            app.Run();
        }
    }
}

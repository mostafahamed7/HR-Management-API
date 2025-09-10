using HR_Management_System.Extentions;
using HR_Management_System.Middelwares;

namespace HR_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Core Services
            builder.Services.AddCoreServices(builder.Configuration);

            // Infrastructure Services
            builder.Services.AddInfrastructureServices(builder.Configuration);

            // Presentation Services
            builder.Services.AddPresentationServices();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Swagger
            builder.Services.AddSwaggerGen();
            builder.Services.AddEndpointsApiExplorer();

            var app = builder.Build();

            app.UseMiddleware<GlobalHandlingMiddelware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseHttpsRedirection();


            app.MapControllers();

            app.Run();
        }
    }
}

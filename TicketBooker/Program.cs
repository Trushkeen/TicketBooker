
using Microsoft.EntityFrameworkCore;
using TicketBooker.Repositories;
using TicketBooker.Repositories.Concretes;
using TicketBooker.Repositories.Interfaces;
using TicketBooker.Services.Concretes;
using TicketBooker.Services.Interfaces;

namespace TicketBooker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<ITripsService, TripsService>();
            builder.Services.AddScoped<IPlacesService, PlacesService>();
            builder.Services.AddScoped<ITicketsService, TicketsService>();

            builder.Services.AddScoped<IPlacesRepository, PlacesRepository>();
            builder.Services.AddScoped<ITripsRepository, TripsRepository>();
            builder.Services.AddScoped<ITicketsRepository, TicketsRepository>();

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();

                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    dbContext.Database.Migrate();
                }
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

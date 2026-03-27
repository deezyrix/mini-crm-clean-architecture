using Application.Deals.AddNote;
using Application.Deals.ChangeDealStage;
using Application.Deals.CreateDeal;
using Domain.Common;
using Domain.Deals;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // dbcontext reg
            builder.Services.AddDbContext<CrmDbContext>(options =>
                options.UseSqlite("Data Source = crm.db"));
            // repository and UoW DI reg
            builder.Services.AddScoped<IDealRepository, DealRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            // handlers reg
            builder.Services.AddScoped<CreateDealHandler>();
            builder.Services.AddScoped<ChangeDealStageHandler>();
            builder.Services.AddScoped<AddNoteHandler>();

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapControllers();

            app.Run();
        }
    }
}

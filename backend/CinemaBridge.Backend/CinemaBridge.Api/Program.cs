using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.SearchPipeline;
using CinemaBridge.Infrastructure.ExternalMovieApis.Omdb;
using CinemaBridge.Infrastructure.ExternalMovieApis.Tmdb;
using CinemaBridge.Infrastructure.Options;
using CinemaBridge.Infrastructure.Persistence;
using CinemaBridge.Infrastructure.SearchAudit;
using Microsoft.EntityFrameworkCore;

namespace CinemaBridge.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            const string frontendCorsPolicy = "CinemaBridgeFrontendPolicy";

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(frontendCorsPolicy, policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:4200",
                            "https://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            builder.Services.AddDbContext<CinemaBridgeDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("CinemaBridgeDatabase")));

            builder.Services.Configure<OmdbGatewayOptions>(
                builder.Configuration.GetSection("ExternalMovieApis:Omdb"));

            builder.Services.Configure<TmdbGatewayOptions>(
                builder.Configuration.GetSection("ExternalMovieApis:Tmdb"));

            builder.Services.AddHttpClient();

            builder.Services.AddMemoryCache();

            builder.Services.AddScoped<IFilmLookupGateway, OmdbFilmLookupGateway>();
            builder.Services.AddScoped<IFilmLookupGateway, TmdbFilmLookupGateway>();

            builder.Services.AddScoped<ISearchAuditWriter, EfSearchAuditWriter>();

            builder.Services.AddScoped<IFilmQueryCoordinator, FilmQueryCoordinator>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors(frontendCorsPolicy);

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
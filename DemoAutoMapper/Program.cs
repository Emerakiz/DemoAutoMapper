using DemoAutoMapper.Data.Interfaces;
using DemoAutoMapper.Data.Repos;
using Microsoft.Extensions.DependencyInjection;

namespace DemoAutoMapper
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            //Automapper sätts här som en service som kan injecteras i controllers eller andra services
            builder.Services.AddAutoMapper(typeof(Program));

            builder.Services.AddScoped<IPersonRepo, PersonRepo>();

            var app = builder.Build();

            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.Run();
        }
    }
}

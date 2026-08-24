using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1. Add SignalR infrastructure dependency so EnrollmentsController can resolve its constructor
            services.AddSignalR();

            // 2. Locate and isolate the real DB Context registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType.IsSubclassOf(typeof(DbContext)) || d.ServiceType.Name == "TmsDbContext");

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<TmsDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            });
        });
    }
}

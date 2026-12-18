using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shop.WinForms.Forms;
using Shop.WinForms.Services;

namespace Shop.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var host = CreateHostBuilder().Build();

        var mainForm = host.Services.GetRequiredService<MainForm>();

        Application.Run(mainForm);
    }

    private static IHostBuilder CreateHostBuilder()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                var baseUrl = context.Configuration["Api:BaseUrl"]
                    ?? throw new InvalidOperationException(
                        "Api:BaseUrl is not configured.");

                services.AddHttpClient<GoodsApiClient>(client =>
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                });
                services.AddHttpClient<ShopsApiClient>(client =>
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                });
                services.AddHttpClient<ClientsApiClient>(client =>
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

                services.AddTransient<MainForm>();
                services.AddTransient<GoodsForm>();
                services.AddTransient<ShopsForm>();
                services.AddTransient<ClientsForm>();
            });
    }
}


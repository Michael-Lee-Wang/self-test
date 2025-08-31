using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Configuration;

namespace webview2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new ThreadExceptionEventHandler((object sender, ThreadExceptionEventArgs e) =>
            {

            });
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler((object sender, UnhandledExceptionEventArgs e) =>
            {

            });

            AppBuilder.Build();


            Application.Run(new Form1());
        }
    }

    internal static class AppBuilder
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        public static IConfiguration Configuration { get; private set; }
        public static IHost _host { get; private set; }
        public static void Build()
        {
            var hostBuilder = Host.CreateDefaultBuilder(null);
            hostBuilder
                .ConfigureLogging((hostBuilderContext, loggdingBuilder) =>
                {
                    loggdingBuilder.ClearProviders();
                    // log provider
                }).ConfigureAppConfiguration((hostContext, configurationBuilder) =>
                {
                    configurationBuilder
                       .SetBasePath(AppContext.BaseDirectory)
                       .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                    Configuration = configurationBuilder.Build();
                }).ConfigureServices((hostContext, services) =>
                {
                    ConfigureServices(services);
                });

            _host = hostBuilder.Build();
            var servicesScope = _host.Services.CreateScope();
            ServiceProvider = servicesScope.ServiceProvider;
        }
        private static void ConfigureServices(IServiceCollection services)
        {
            //services.AddSingleton<IServiceProvider>(p => ServiceProvider);
            //services.AddTransient<MainWindow>();
            //services.AddTransient<System.Timers.Timer>();
            //services.AddHttpClient(Consts.IgnoreSslClient, client => {
            //    client.DefaultRequestVersion = HttpVersion.Version20;
            //    client.Timeout = TimeSpan.FromSeconds(30);
            //}).ConfigurePrimaryHttpMessageHandler(sp => new HttpClientHandler
            //{
            //    AllowAutoRedirect = false,
            //    ServerCertificateCustomValidationCallback = (message, certificate2, arg3, arg4) => true,
            //    SslProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12 | SslProtocols.Ssl2 | SslProtocols.Ssl3 | SslProtocols.Tls13
            //});

            //services.AddTransient<PageLogin>();
            //services.AddTransient<PageCandidateInfo>();
            //services.AddTransient<PageExamInfo>();
            //services.AddTransient<PageDuringTheExam>();

            //services.AddSingleton<virtualKeyBoard>();

            //services.AddSingleton<ExamContext>();

            ////services.AddScoped<Monitor0>();

            //services.Configure<Appsettings>(Configuration.GetSection(nameof(Appsettings)));
            //services.UseIdCardScanner(Configuration);
            //services.UseQrScanner(Configuration);
            ////services.UseVideoAudio(Configuration);
            //services.UseFileSync(Configuration);
            //services.UseRtmpStreamService(Configuration);

            //services.AddScoped<ISampleService, SampleService>();
        }
    }
}
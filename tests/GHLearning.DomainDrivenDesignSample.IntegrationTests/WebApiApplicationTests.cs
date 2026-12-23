using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OpenTelemetry.Exporter;

namespace GHLearning.DomainDrivenDesignSample.IntegrationTests;

/// <summary>
/// 隔離測試用的主機：連線字串指向無法解析的 .invalid 主機，並移除會對外連線的背景服務（MassTransit、OpenTelemetry）。
/// </summary>
internal class WebApiApplicationTests(Action<IWebHostBuilder>? webHostConfigure = null) : WebApplicationFactory<Program>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		// Program.cs 在 Build 之前就會讀取這些設定，因此必須以 UseSetting 覆寫
		_ = builder
			.UseSetting("OtlpEndpointUrl", "http://otlp.invalid:4317/")
			.UseSetting("ConnectionStrings:Redis", "redis.invalid:6379,abortConnect=false")
			.UseSetting("ConnectionStrings:RabbitMQ", "amqp://rabbitmq.invalid:5672")
			.UseSetting("ConnectionStrings:MongoDB", "mongodb://mongodb.invalid:27017")
			.ConfigureAppConfiguration((context, config) =>
			{
				// 清除原有的設定來源
				config.Sources.Clear();

				// 模擬載入 appsettings.json
				config
					.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
					.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
					.AddEnvironmentVariables();
			})
			.ConfigureServices(services => _ = services.AddSingleton<IConfigureOptions<OtlpExporterOptions>>(
				sp => new ConfigureNamedOptions<OtlpExporterOptions>(
					Options.DefaultName,
					// OpenTelemetry 1.22 會把此值設定到 HttpClient.Timeout，必須大於 0；設為 1ms 讓測試不等待匯出
					exporterOptions => exporterOptions.TimeoutMilliseconds = 1)))
			.ConfigureTestServices(services =>
			{
				// 只保留 Web 主機本身
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && x.ImplementationType?.Name != "GenericWebHostService")
					.ToArray())
				{
					services.Remove(descriptor);
				}
			});

		webHostConfigure?.Invoke(builder);
	}
}
using System.Net;
using CorrelationId;
using GHLearning.DomainDrivenDesignSample.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GHLearning.DomainDrivenDesignSample.IntegrationTests;

public class WebApiStartupTests
{
	[Fact]
	public void Host_KeepsOnlyTheWebServer()
	{
		using var web = new WebApiApplicationTests();

		var hostedService = Assert.Single(web.Services.GetServices<IHostedService>());

		Assert.Equal("GenericWebHostService", hostedService.GetType().Name);
	}

	[Fact]
	public async Task Live_IsHealthyWithoutAnyDependency()
	{
		using var web = new WebApiApplicationTests();

		var response = await web.CreateDefaultClient().GetAsync("/live");

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task Response_CarriesTheCorrelationIdAndTraceHeaders()
	{
		using var web = new WebApiApplicationTests();
		using var request = new HttpRequestMessage(HttpMethod.Get, "/live");
		request.Headers.Add(CorrelationIdOptions.DefaultHeader, "correlation");

		var response = await web.CreateDefaultClient().SendAsync(request);

		Assert.Equal("correlation", Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)));
		Assert.True(response.Headers.Contains(TraceHeaders.TraceFlag));
	}

	[Fact]
	public async Task OpenApi_DescribesTheAnnouncementEndpoints()
	{
		using var web = new WebApiApplicationTests();

		var json = await web.CreateDefaultClient().GetStringAsync("/openapi/v1.json");

		Assert.Contains("/api/announcement/{id}", json, StringComparison.OrdinalIgnoreCase);
	}
}

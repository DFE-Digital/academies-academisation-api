using System;
using System.Net;
using System.Net.Http.Json;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Dfe.Academies.Academisation.IService.ServiceModels.Legacy.ProjectAggregate;
using Dfe.Academies.Academisation.Service.Queries.SignificantChange;
using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IntegrationTest.Extensions;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dfe.Academies.Academisation.IntegrationTest.SignificantChange;

public class SubtypeTests(TestWebApplicationFactory factory) : IClassFixture<TestWebApplicationFactory>
{
	[Theory]
	[InlineData(SignificantChangeSubtype.AddSatelliteSite)]
	[InlineData(SignificantChangeSubtype.TransferAcademyToAnotherSite)]
	public async Task Put_PersistsSubtype_AndGetReturnsCompletedTask(SignificantChangeSubtype subtype)
	{
		var client = factory.CreateClient();
		var project = SignificantChangeProject.Create(
			new SignificantChangeProjectOptions(123456, 1, "Test Trust", "12345678", "Change of age range", "Test School"),
			DateTime.UtcNow);
		factory.Context.Add(project);
		await factory.Context.SaveChangesAsync();

		var response = await client.PutAsJsonAsync($"/significant-change/{project.Id}/Subtype",
			new SetSignificantChangeSubtypePublicCommand(subtype));

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		factory.Context.ChangeTracker.Clear();
		var updated = await factory.Context.Set<SignificantChangeProject>()
			.Include(x => x.Details).SingleAsync(x => x.Id == project.Id);
		Assert.Equal(subtype, updated.Details.Subtype);

		var (statusCode, result) = await client.GetDeserialized<SignificantChangeProjectGetByIdResponse>($"/significant-change/{project.Id}");
		Assert.Equal(HttpStatusCode.OK, statusCode);
		Assert.NotNull(result);
		Assert.Equal(subtype, result.Subtype.Subtype);
		Assert.Equal(nameof(SignificantChangeTaskStatus.Completed), result.Subtype.Status);
	}

		[Fact]
		public async Task Search_ReturnsSubtypeOnProject()
		{
			var client = factory.CreateClient();
			var project = SignificantChangeProject.Create(
				new SignificantChangeProjectOptions(123456, 1, "Test Trust", "12345678", "Change of age range", "Test School"),
				DateTime.UtcNow);
			project.SetSubtype(SignificantChangeSubtype.RemoveSatelliteSite);
			factory.Context.Add(project);
			await factory.Context.SaveChangesAsync();

			var response = await client.PostAsJsonAsync("/significant-change/search", new GetSignificantProjectsQuery(1, 1000));

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			using var result = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

			var item = result.RootElement.GetProperty("data").EnumerateArray()
				.Single(x => x.GetProperty("id").GetInt32() == project.Id);

			Assert.Equal("RemoveSatelliteSite", item.GetProperty("significantChangeSubtype").GetString());
		}

	[Fact]
	public async Task Put_WhenSubtypeMissing_ReturnsBadRequest()
	{
		var client = factory.CreateClient();
		var project = SignificantChangeProject.Create(
			new SignificantChangeProjectOptions(123456, 1, "Test Trust", "12345678", "Change of age range", "Test School"),
			DateTime.UtcNow);
		factory.Context.Add(project);
		await factory.Context.SaveChangesAsync();

		var response = await client.PutAsJsonAsync($"/significant-change/{project.Id}/Subtype",
			new SetSignificantChangeSubtypePublicCommand(null));

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task Put_WhenProjectDoesNotExist_ReturnsNotFound()
	{
		var client = factory.CreateClient();

		var response = await client.PutAsJsonAsync("/significant-change/99999/Subtype",
			new SetSignificantChangeSubtypePublicCommand(SignificantChangeSubtype.AddSatelliteSite));

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}
}

using CvMaker.Shared;
using CvMaker.Web.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CvMaker.Tests;

public class GenerationProgressTests
{
    [Fact]
    public async Task UploadingHasAUserFacingProgressLabel()
    {
        var html = await RenderAsync(JobStatus.Running, "uploading");

        Assert.Contains("Uploading the PDF", html);
    }

    [Fact]
    public async Task CompletedJobIdentifiesWhichDraftTheScoreDescribes()
    {
        var html = await RenderAsync(JobStatus.Completed, "done", new AtsReview { KeywordCoverage = 73 });

        Assert.Contains("73%", html);
        Assert.Contains("first draft", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Download PDF", html);
    }

    private static async Task<string> RenderAsync(JobStatus status, string stage, AtsReview? review = null)
    {
        await using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var job = new JobDto(Guid.Empty, Guid.Empty, status, stage, 0.9, null, FailureCause.None,
            DateTime.UnixEpoch, null, null, review);
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(GenerationProgress.Job)] = job,
        });

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<GenerationProgress>(parameters);
            return component.ToHtmlString();
        });
    }
}

using Xunit;

namespace Genocs.Cli.Tests;

public sealed class TemplateRunnerTests
{
    [Fact]
    public void FormatDotNetFailureExplainsHowToResolveMissingTemplate()
    {
        string message = TemplateRunner.FormatDotNetFailure(["new", "gnx-webapi"], 103);

        Assert.Equal(
            "No installed .NET template matches 'gnx-webapi' (dotnet exit code 103). Run 'genocs install' and retry.",
            message);
    }

    [Fact]
    public void FormatDotNetFailurePreservesGenericExitCodeMessage()
    {
        string message = TemplateRunner.FormatDotNetFailure(["new", "gnx-webapi"], 1);

        Assert.Equal("dotnet exited with code 1.", message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("-myproject")]
    [InlineData("my project")]
    [InlineData("my*project")]
    public async Task BootstrapCleanArchitectureAsyncThrowsForInvalidNameAsync(string projectName)
    {
        Task action() => TemplateRunner.BootstrapCleanArchitectureAsync(projectName, CancellationToken.None);

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(action);

        Assert.Equal("projectName", exception.ParamName);
    }

    [Fact]
    public async Task BootstrapMicroserviceAsyncThrowsForInvalidCharactersAsync()
    {
        Task action() => TemplateRunner.BootstrapMicroserviceAsync("my/project", CancellationToken.None);

        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task BootstrapBlazorWasmAsyncThrowsForInvalidCharactersAsync()
    {
        Task action() => TemplateRunner.BootstrapBlazorWasmAsync("my?project", CancellationToken.None);

        await Assert.ThrowsAsync<ArgumentException>(action);
    }
}

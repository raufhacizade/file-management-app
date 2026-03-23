namespace FileManagement.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

public sealed class FilesApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FilesApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullCrudFlow_ShouldSucceed()
    {
        using var uploadForm = new MultipartFormDataContent();
        var bytes = Encoding.UTF8.GetBytes("integration-file");
        using var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");

        uploadForm.Add(fileContent, "file", "integration.txt");

        var uploadResponse = await _client.PostAsync("/api/files", uploadForm);
        Assert.Equal(HttpStatusCode.Created, uploadResponse.StatusCode);

        var listResponse = await _client.GetAsync("/api/files");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var downloadResponse = await _client.GetAsync("/api/files/integration.txt");
        Assert.Equal(HttpStatusCode.OK, downloadResponse.StatusCode);

        var downloaded = await downloadResponse.Content.ReadAsStringAsync();
        Assert.Equal("integration-file", downloaded);

        var deleteResponse = await _client.DeleteAsync("/api/files/integration.txt");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Upload_ShouldReturnBadRequest_WhenExtensionIsNotAllowed()
    {
        using var uploadForm = new MultipartFormDataContent();
        var bytes = Encoding.UTF8.GetBytes("bad");
        using var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        uploadForm.Add(fileContent, "file", "not-allowed.exe");

        var response = await _client.PostAsync("/api/files", uploadForm);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Unsupported file type. Allowed extensions: .pdf, .jpeg, .txt.", problem!.Detail);
    }

    [Fact]
    public async Task Upload_ShouldOverwrite_WhenFileNameAlreadyExists()
    {
        using var firstUpload = new MultipartFormDataContent();
        using var firstContent = new ByteArrayContent(Encoding.UTF8.GetBytes("first-version"));
        firstContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        firstUpload.Add(firstContent, "file", "same-name.txt");

        var firstResponse = await _client.PostAsync("/api/files", firstUpload);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        using var secondUpload = new MultipartFormDataContent();
        using var secondContent = new ByteArrayContent(Encoding.UTF8.GetBytes("second-version"));
        secondContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        secondUpload.Add(secondContent, "file", "same-name.txt");

        var secondResponse = await _client.PostAsync("/api/files", secondUpload);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);

        var downloadResponse = await _client.GetAsync("/api/files/same-name.txt");
        Assert.Equal(HttpStatusCode.OK, downloadResponse.StatusCode);

        var downloaded = await downloadResponse.Content.ReadAsStringAsync();
        Assert.Equal("second-version", downloaded);
    }
}
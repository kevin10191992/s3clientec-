using Amazon;
using Amazon.S3;
using Microsoft.AspNetCore.Mvc;
using s3cliente;
using Scalar.AspNetCore;

DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSingleton<S3Options>(_ => new S3Options
{
    Provider = Environment.GetEnvironmentVariable("S3_PROVIDER") ?? "AWS",
    AccessKey = Environment.GetEnvironmentVariable("S3_ACCESS_KEY")!,
    SecretKey = Environment.GetEnvironmentVariable("S3_SECRET_KEY")!,
    Region = Environment.GetEnvironmentVariable("S3_REGION") ?? "us-east-1",
    ServiceUrl = Environment.GetEnvironmentVariable("S3_SERVICE_URL"),
    ForcePathStyle = bool.Parse(Environment.GetEnvironmentVariable("S3_FORCE_PATH_STYLE") ?? "false")
});

builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var opt = sp.GetRequiredService<S3Options>();

    var config = new Amazon.S3.AmazonS3Config();

    if (opt.Provider == "MinIO")
    {
        config.ServiceURL = opt.ServiceUrl;
        config.ForcePathStyle = opt.ForcePathStyle;
    }
    else
    {
        config.RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(opt.Region);
    }

    return new Amazon.S3.AmazonS3Client(opt.AccessKey, opt.SecretKey, config);
});

builder.Services.AddScoped<IS3Service, S3Proxy>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("swagger");
}

app.UseHttpsRedirection();

app.MapPost("/upload", async (IS3Service s3, IFormFile file) =>
{
    using var stream = file.OpenReadStream();
    await s3.UploadAsync("test", file.FileName, stream);
    return Results.Ok();
}).DisableAntiforgery();

app.MapPost("/download", async (IS3Service s3, [FromBody] RequestDownload req) =>
{
    var resp=await s3.DownloadAsync("test", req.Key);
    return Results.File(resp, "application/octet-stream", req.Key);
});

await app.RunAsync();

using System;
using System.IO;
using TextExtractor.Services;



var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<TextExtractionService>();
builder.Services.AddScoped<TrOCRService>();
builder.Services.AddScoped<HuggingFaceModelService>();
builder.Services.AddScoped<ModelDownloadService>();



// Configure CORS for local development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
    builder =>
    {
        builder
      .AllowAnyOrigin()
      .AllowAnyMethod()
      .AllowAnyHeader();
    });
});



var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();



// Serve the default HTML page
app.MapFallbackToFile("index.html");



app.Run();
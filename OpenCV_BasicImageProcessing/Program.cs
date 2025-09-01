using OpenCV_BasicImageProcessing.Services;
using OpenCV_BasicImageProcessing.Services.ImageProcessingStrategies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IFileRepository, FileRepository>();
builder.Services.AddSingleton<IImageProcessor, ImageProcessor>();
builder.Services.AddSingleton<IVideoProcessor, VideoProcessor>();
builder.Services.AddSingleton<IProcessingStrategy, CannyEdgeStrategy>();
builder.Services.AddSingleton<IProcessingStrategy, HumanDetectionStrategy>();
builder.Services.AddSingleton<IProcessingStrategy, FeatureDetectionStrategy>();
builder.Services.AddSingleton<IProcessingStrategy, MotionDetectionStrategy>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

string outputDir = Path.Combine(app.Environment.WebRootPath, "output");
if (!Directory.Exists(outputDir))
{
    Directory.CreateDirectory(outputDir);
}

app.Run();

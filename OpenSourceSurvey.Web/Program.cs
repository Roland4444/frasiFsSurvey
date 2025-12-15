using OpenSourceSurvey.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// API endpoint for form submission
app.MapPost("/submit", async (HttpContext context) =>
{
    try
    {
        var form = await context.Request.ReadFormAsync();
        var response = Handlers.parseForm(form);
        
        if (Handlers.saveToCsv(response))
        {
            context.Response.StatusCode = 200;
            var message = response.Language == "fa" 
                ? "با تشکر! پاسخ شما با موفقیت ارسال شد."
                : "Спасибо за участие в опросе! Результаты сохранены.";
            await context.Response.WriteAsync(message);
        }
        else
        {
            context.Response.StatusCode = 500;
            var error = response.Language == "fa"
                ? "خطا در ذخیره‌سازی داده‌ها"
                : "Ошибка при сохранении данных.";
            await context.Response.WriteAsync(error);
        }
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("Ошибка сервера");
    }
});

app.Run();
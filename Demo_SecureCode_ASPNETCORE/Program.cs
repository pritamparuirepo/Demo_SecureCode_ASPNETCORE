var builder = WebApplication.CreateBuilder(args);

// ADDING HTTPS redirection (forceing HTTP to HTTPS)Secure connection
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 443; // Standard HTTPS port
    // port no for http is 80
});

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

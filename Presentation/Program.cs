using API.Authorization;
using AutoMapper;
using ElasticSearch;
using Hangfire;
using Hangfire.SqlServer;
using HealthChecks.UI.Client;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Options;
using NLog;
using Presentation.Extensions;
using Presentation.Filters;
using Presentation.Middleware;
using Presentation.Middleware.RateLimiting;
using Presentation.WorkerService;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

string EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
Console.WriteLine(EnvironmentName);
if (string.IsNullOrEmpty(EnvironmentName) || EnvironmentName != "Docker")
{
    builder.Configuration.AddJsonFile($"appsettings.json", true);
    Console.WriteLine($"loading ... appsettings.json");
}
else
{
    builder.Configuration.AddJsonFile($"appsettings.{EnvironmentName}.json", true);
    Console.WriteLine($"loading ... appsettings.{EnvironmentName}.json");
}

#if DEBUG
#else
    builder.Configuration.AddJsonFile("hostsettings.json", optional: true, reloadOnChange: true);
#endif
LogManager.LoadConfiguration(string.Concat(Directory.GetCurrentDirectory(),
    "/nlog.config"));

// Add Extention to the builder
builder.Services.ConfigureCors();
builder.Services.ConfigureApiVersioning(builder.Configuration);
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<PermissionsMiddleware>();
builder.Services.AddScoped<RequestSizeMiddleware>();

builder.Services.ConfigureIISIntegration();
builder.Services.ConfigureLoggerService();
builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.SetOptions(builder.Configuration);
builder.Services.AddElasticSearchClient(builder.Configuration);
builder.Services.AddHttpClient();
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.AddAuthentication();
builder.Services.ConfigureIdentity();
builder.Services.AddHealthChecks();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddOptions();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddResponseCaching();
builder.Services.ConfigureSwagger();


var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new Service.MappingProfile());
    mc.AddProfile(new Presentation.MappingProfile());
});

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

builder.Services.AddMemoryCache();
builder.Services.AddMiniProfiler(option => option.RouteBasePath = "/profiler").AddEntityFramework();


//builder.Services.AddScoped<ValidationFilterAttribute>();

//var modelBuilder = new ODataConventionModelBuilder();
//modelBuilder.EntitySet<ECommerceUserDto>("ECommerceOData");
//modelBuilder.EntitySet<PersonResponseDto>("PersonOData");

builder.Services.AddControllers(config => { }).AddXmlDataContractSerializerFormatters()
  .AddApplicationPart(typeof(Presentation.AssemblyReference).Assembly)
  .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
  //.AddOData( options => options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(null).AddRouteComponents( "odata", modelBuilder.GetEdmModel()));

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
    //options.InvalidModelStateResponseFactory = actionContext =>
    //{
    //    ValidationProblemDetails error = actionContext.ModelState
    //        .Where(e => e.Value.Errors.Count > 0)
    //        .Select(e => new ValidationProblemDetails(actionContext.ModelState)).FirstOrDefault();
    //    return new BadRequestObjectResult(error);
    //};
});

builder.Services.ConfigureSMSSender(builder.Configuration);

builder.Services.ConfigureJWT();
builder.Services.AddHealthChecks()
       .AddSqlServer(builder.Configuration.GetConnectionString("sqlConnection"));

builder.Services.AddHangfire(configuration => configuration
       .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
       .UseSimpleAssemblyNameTypeSerializer()
       .UseRecommendedSerializerSettings()
       .UseSqlServerStorage(builder.Configuration.GetConnectionString("hangfireConnection"), new SqlServerStorageOptions
       {
           CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
           SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
           QueuePollInterval = TimeSpan.Zero,
           UseRecommendedIsolationLevel = true,
           DisableGlobalLocks = true
       }));
builder.Services.AddHangfireServer();

builder.Services.AddHostedService<ScopedBackgroundService>();
builder.Services.AddScoped<IScopedProcessingService, DefaultScopedProcessingService>();

builder.Services.AddMvc(option => option.EnableEndpointRouting = false);

builder.Services.AddControllers();


var app = builder.Build();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseHsts();

// Configure the HTTP request pipeline.
var logger = app.Services.GetRequiredService<ILoggerManager>();
app.ConfigureExceptionHandler(logger);
if (app.Environment.IsProduction())
    app.UseHsts();
//app.UseHttpsRedirection();
app.UseHangfireDashboard("/hangfire");

app.UseStaticFiles();

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

//if (app.Environment.IsDevelopment())
{
    app.UseMiniProfiler();
    //results
    //results-index
    //results-list
}

app.UseResponseCaching();
app.UseSwagger();
app.UseSwaggerUI(u =>
{
    //u.InjectStylesheet("/css/swagger.css");
    u.SwaggerEndpoint("/swagger/v1/swagger.json", "Tina Api v1.0");
    u.SwaggerEndpoint("/swagger/v2/swagger.json", "Tina Api v2.0");
});
app.UseRateLimiting();
app.UseMiddleware<RequestSizeMiddleware>();

app.UseMvc(routes =>
{
    routes.MapRoute(
        name: "default",
        template: "{controller=Home}/{action=Index}/{id?}");
});


app.MapControllers();

Console.WriteLine("Tina Famework 1.0.0.0");

app.Run();

NewtonsoftJsonPatchInputFormatter GetJsonPatchInputFormatter() =>
    new ServiceCollection().AddLogging().AddMvc().AddNewtonsoftJson()
    .Services.BuildServiceProvider()
    .GetRequiredService<IOptions<MvcOptions>>().Value.InputFormatters
    .OfType<NewtonsoftJsonPatchInputFormatter>().First();

//https://nishanc.medium.com/redis-as-a-distributed-cache-on-net-6-0-949ef5b795ee


// https://briancaos.wordpress.com/2019/11/29/net-core-catch-model-binding-exceptions/ model binding error handle 
using Asp.Versioning;
using CDNManager;
using CDNManager.Config;
using CDNManager.Contract;
using CrossCutting.LoggerService;
using ElasticSearch.PermissionDto;
using Entities.Models;
using Infrastructure.Common.ElasticSearch.Contract;
using Infrastructure.Common.RedisCache.Config;
using Infrastructure.Common.RedisCache.Context;
using Infrastructure.Contracts;
using Infrastructure.Contracts.DapperRepository;
using Infrastructure.Contracts.Payment.Mellat;
using Infrastructure.Contracts.Service;
using MagfaSMSSender.Config;
using MailKitEmailSender;
using MellatPaymentGateway.Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ParsianPaymentGateway.Config;
using ParsianPaymentGateway.Contract;
using RabbitMQHelper;
using RabbitMQHelper.Config;
using RabbitMQHelper.Contract;
using RedisCache;
using RedisCache.Permission;
using RedisCache.RedisRepository;
using RedisCache.Token;
using Repository;
using Repository.ECommerce.DapperRepository.Search;
using Repository.ECommerce.UnitOfWork;
using Repository.User.UnitOfWork;
using Service.Cart;
using Service.Comment;
using Service.Common;
using Service.ECommerce;
using Service.Factor;
using Service.FactorDetail;
using Service.Message;
using Service.Observation;
using Service.Permission;
using Service.Person;
using Service.ProblemReport;
using Service.Product;
using Service.Search;
using Service.Token;
using Service.User;
using Service.UserRole;

//using Service.Token;

namespace Presentation.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureCors(this IServiceCollection services) =>
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder =>
            builder.SetIsOriginAllowed(_ => true)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .Build());
            //.WithExposedHeaders("X-Pagination"));
        });

    public static void ConfigureIISIntegration(this IServiceCollection services) =>
        services.Configure<IISOptions>(options =>
        {
        });

    public static void ConfigureLoggerService(this IServiceCollection services) =>
        services.AddSingleton<ILoggerManager, LoggerManager>();

    public static void ConfigureApiVersioning(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApiVersioning()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
            });
    }

    public static void ConfigureRepositoryManager(this IServiceCollection services)
    {
        services.AddScoped<Repository.User.IUserRepository, Repository.User.UserRepository>();
        services.AddScoped<IUserUnitOfWork, UserUnitOfWork>();

        //services.AddScoped<IBiRepository, BiRepository>();
        services.AddScoped<IECommerceUnitOfWork, ECommerceUnitOfWork>();

        services.AddScoped<IRedisContext, DefaultRedisContext>();
        services.AddScoped<IPermissionRedisRepository, PermissionRedisRepository>();
        services.AddScoped<ITokenRedisRepository, TokenRedisRepository>();
        services.AddScoped<ISearchDapperRepository, SearchDapperrepository>();

        services.AddSingleton<IConnectionManagement, ConnectionManagement>();
        services.AddSingleton<IQueuePool, QueuePool>();

        services.AddScoped<IMinIoService, MinIoService>();

        services.AddScoped<IEmailService, EmailService>();

        services.AddScoped<IFtpService, FtpService>();
        services.AddScoped<ISFTPManager, SFTPManager>();

        services.AddScoped<IMellatPaymentGateway, MellatPaymentGateway.MellatPaymentGateway>();
        services.AddScoped<IParsianPaymentGateway, ParsianPaymentGateway.ParsianPaymentGateway>();

    }

    public static void ConfigureServiceManager(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPersonService, PersonService>();

        services.AddScoped<ICommonService, CommonService>();
        services.AddScoped<ISmsVerificationCodeHistoryService, SmsVerificationCodeHistoryService>();
        services.AddScoped<IFileService, FileService>();

        services.AddScoped<IECommerceService, ECommerceiUserService>();

        services.AddScoped<IPermissionService, PermissionService>();

        services.AddScoped<ICommentService, CommentService>();

        services.AddScoped<ISearchservice, SearchService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IUserRoleService, UserRoleService>();

        services.AddScoped<IPermissionDtoDocumentRepository, PermissionDtoDocumentRepository>();

        services.AddScoped<IProblemReportService, ProblemReportService>();

        services.AddScoped<IEmailSenderService, EmailSenderService>();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IFactorService, FactorService>();
        services.AddScoped<IFactorDetailService, FactorDetailService>();
        services.AddScoped<ICartService, CartService>();
    }

    public static void ConfigureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(swagger =>
        {
            swagger.SwaggerDoc("v1", new OpenApiInfo { Title = "Tina Famework 1.0.0.0", Version = "v1" });
            swagger.SwaggerDoc($"v2", new OpenApiInfo
            {
                Title = "Tina",
                Version = "v2.0",
                Description = ""
            });

            swagger.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
            });
            swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {{new OpenApiSecurityScheme{Reference = new OpenApiReference{Type = ReferenceType.SecurityScheme,Id = "Bearer"}},new string[] {}}});
            var filePath = Path.Combine(System.AppContext.BaseDirectory, "Presentation.xml");
            swagger.IncludeXmlComments(filePath);
        });
    }

    public static void ConfigureSMSSender(this IServiceCollection services, IConfiguration configuration)
    {
        string? apiKey = configuration.GetSection("SMSInformation:API_KEY").Value;
        string ApiKey = apiKey != null ? apiKey : "Null";
        if (configuration.GetSection("SMSSender").Value == "Kavenegar")
        {
            services.AddScoped<ISMSSender>(sp => new Kavenegar.SMSSenderKavenegar(ApiKey));
        }
        else if (configuration.GetSection("SMSSender").Value == "Magfa")
        {
            services.AddScoped<ISMSSender, MagfaSMSSender.MagfaSMSSender>();
        }
    }

    public static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("sqlConnection")));
        services.AddDbContext<ECommerceContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("BiConnection"));
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });//, ServiceLifetime.Transient);
    }
    public static void ConfigureIdentity(this IServiceCollection services)
    {
        var builder = services.AddIdentity<User, IdentityRole>(o =>
        {
            o.Password.RequireDigit = true;
            o.Password.RequireLowercase = false;
            o.Password.RequireUppercase = false;
            o.Password.RequireNonAlphanumeric = false;
            o.Password.RequiredLength = 6;
            o.User.RequireUniqueEmail = true;
        })
            .AddEntityFrameworkStores<RepositoryContext>()
            .AddDefaultTokenProviders();
    }

    public static void SetOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RadisDBConfigs>(options => configuration.GetSection("RadisDBConfigs").Bind(options));
        //services.Configure<MellatServiceConfig>(options => configuration.GetSection("MellatServiceConfig").Bind(options));
        //services.Configure<MagfaConfiguration>(options => configuration.GetSection("MagfaConfiguration").Bind(options));
        services.Configure<ConnectionFactoryModel>(options => configuration.GetSection("RabbitConnectionFactory").Bind(options));
        //services.Configure<MinioConfig>(options => configuration.GetSection("MinioConfig").Bind(options));
        //services.Configure<FtpConfig>(options => configuration.GetSection("FtpConfig").Bind(options));
        //services.Configure<ParsianServiceConfig>(options => configuration.GetSection("ParsianServiceConfig").Bind(options));
        //
    }
}

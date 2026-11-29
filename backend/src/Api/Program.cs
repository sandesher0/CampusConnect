using System.Text;
using API.ExceptionHandlers;
using Application.Facades;
using Application.Ports;
using Application.UseCase;
using Infrastructure;
using Infrastructure.Facades;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Modules.Auth.Facades;
using Modules.Auth.Services;
using Modules.Auth.Options;
using Modules.Auth.Ports;
using Modules.Users.Facades;
using Modules.Users.Ports;
using SharedKernel.Interfaces;
using Modules.Communities.Ports;
using Modules.Communities.Facades;
using Modules.Events.Ports;
using Modules.Events.Facades;
using Modules.Notifications.Facades;
using Modules.Notifications.Options;
using Modules.Notifications.Ports;
using Communities.Ports;
using FluentValidation;
using Api.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
                  "http://localhost:3000",
                  "https://campus-connect-frontend-dqftc4ddd8ejbwd5.indiasouthcentral-01.azurewebsites.net"
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add MVC services for controllers with FluentValidation filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationActionFilter>();
});

// Register all FluentValidation validators from Api assembly
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.Configure<JwtOptions>(
       builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.Configure<NotificationOptions>(
       builder.Configuration.GetSection(NotificationOptions.SectionName));

// Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Dependency Injection
builder.Services.AddScoped<
    Modules.Auth.Ports.IAccountRepository,
    AccountRepository>();

builder.Services.AddScoped<
    IUserRegistrationRepository,
    UserRegistrationRepository>();

builder.Services.AddScoped<
    IAccountRegistrationFacade,
    AccountRegistrationFacade>();

builder.Services.AddScoped<
    IUserRegistrationFacade,
    UserRegistrationFacade>();

builder.Services.AddScoped<
    IAccountLoginFacade,
    LoginFacade>();

builder.Services.AddScoped<
    IGetCurrentUserFacade,
    GetCurrentUserFacade>();

builder.Services.AddScoped<
    IUserProfileRepository,
    UserProfileRepository>();

builder.Services.AddScoped<
    IUpdateProfileFacade,
    UpdateProfileFacade>();

builder.Services.AddScoped<
    IGetUserIdByAccountIdFacade,
    GetUserIdByAccountIdFacade>();

builder.Services.AddScoped<
    ICreateCommunityFacade,
    CreateCommunityFacade>();

builder.Services.AddScoped<
    Modules.Communities.Policies.ICommunityCreationPolicy,
    Modules.Communities.Policies.CommunityCreationPolicy>();

builder.Services.AddScoped<
    ICommunityRepository,
    CommunityRepository>();

builder.Services.AddScoped<
    ICommunityMemberRepository,
    CommunityMemberRepository>();
builder.Services.AddScoped<
    ICommunityPostRepository,
    CommunityPostRepository>();
builder.Services.AddScoped<
    ICommunityInviteRepository,
    CommunityInviteRepository>();
builder.Services.AddScoped<
    ICreateCommunityPostFacade,
    CreateCommunityPostFacade>();
builder.Services.AddScoped<
    IGetCommunityPostsFacade,
    GetCommunityPostsFacade>();

builder.Services.AddScoped<
    IChangePasswordFacade,
    ChangePasswordFacade>();

builder.Services.AddScoped<
    ICreateEventFacade,
    CreateEventFacade>();
builder.Services.AddScoped<
    ICreateEventUseCase,
    CreateEventUseCase>();
builder.Services.AddScoped<
    Modules.Events.Policies.IEventCreationPolicy,
    Modules.Events.Policies.EventCreationPolicy>();

builder.Services.AddSingleton<
    IPasswordHasher,
    PasswordHasher>();

builder.Services.AddSingleton<
    ITokenGenerator,
    TokenGenerator>();



builder.Services.AddScoped<
    IEventRepository,
    EventRepository>();

builder.Services.AddScoped<
    ICreateEventFacade,
    CreateEventFacade>();

builder.Services.AddScoped<
    ICreateEventUseCase,
    CreateEventUseCase>();

builder.Services.AddScoped<
    IGetUserIdByAccountIdFacade,
    GetUserIdByAccountIdFacade>();

builder.Services.AddScoped<
    IEventRepository,
    EventRepository>();

builder.Services.AddScoped<
    IGetAllPublicCommunitiesFacade,
    GetAllPublicCommunitiesFacade>();

builder.Services.AddScoped<
    IGetCommunityFacade,
    GetCommunityFacade>();

builder.Services.AddScoped<
    IGetMyCommunitiesFacade,
    GetMyCommunityFacade>();

builder.Services.AddScoped<
    IEnsureCanCreateEventFacade,
    EnsureCanCreateEventFacade>();

builder.Services.AddScoped<
    IGetAllPublicEventFacade,
    GetAllPublicEventFacade>();

builder.Services.AddScoped<
    IJoinPublicCommunityUseCase,
    JoinPublicCommunityUseCase>();
builder.Services.AddScoped<
    ICreatePrivateCommunityInviteUseCase,
    CreatePrivateCommunityInviteUseCase>();
builder.Services.AddScoped<
    IJoinPrivateCommunityByInviteUseCase,
    JoinPrivateCommunityByInviteUseCase>();
builder.Services.AddScoped<
    IApprovePrivateCommunityMemberUseCase,
    ApprovePrivateCommunityMemberUseCase>();
builder.Services.AddScoped<
    IGetEventDetailsUseCase,
    GetEventDetailsUseCase>();
builder.Services.AddScoped<
    IGetCommunityDetailsUseCase,
    GetCommunityDetailsUseCase>();
builder.Services.AddScoped<
    ICreateCommunityPostUseCase,
    CreateCommunityPostUseCase>();
builder.Services.AddScoped<
    IGetCommunityPostsUseCase,
    GetCommunityPostsUseCase>();
builder.Services.AddScoped<
    IGetCommunityEventsUseCase,
    GetCommunityEventsUseCase>();

builder.Services.AddScoped<
    IJoinPublicCommunityFacade,
    JoinPublicCommunityFacade>();
builder.Services.AddScoped<
    ICreatePrivateCommunityInviteFacade,
    CreatePrivateCommunityInviteFacade>();
builder.Services.AddScoped<
    IJoinPrivateCommunityByInviteFacade,
    JoinPrivateCommunityByInviteFacade>();
builder.Services.AddScoped<
    IApprovePrivateCommunityMemberFacade,
    ApprovePrivateCommunityMemberFacade>();

builder.Services.AddScoped<
    ICommunityMembershipEligibilityFacade,
    CommunityMembershipEligibilityFacade>();

builder.Services.AddScoped<
    ISearchCommunityFacade,
    SearchCommunityFacade>();

builder.Services.AddScoped<
    IGetEventFacade,
    GetEventFacade>();

builder.Services.AddScoped<
    ICheckCommunityMembershipFacade,
    CheckCommunityMembershipFacade>();

builder.Services.AddScoped<
    IJoinEventUseCase,
    JoinEventUseCase>();

builder.Services.AddScoped<
    ICheckEventReservationStatusFacade,
    CheckEventReservationStatusFacade>();

builder.Services.AddScoped<
    ICreateEventReservationFacade,
    CreateEventReservationFacade>();

builder.Services.AddScoped<
    IEventReservationRepository,
    EventReservationRepository>();

builder.Services.AddScoped<
    IGetEventReservationDetailsFacade,
    GetEventReservationDetailsFacade>();

builder.Services.AddScoped<
    IGetMyEventReservationsFacade,
    GetMyEventReservationsFacade>();

builder.Services.AddScoped<
    ICancelEventReservationFacade,
    CancelEventReservationFacade>();

builder.Services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
builder.Services.AddScoped<IGetUserLimitsUseCase, GetUserLimitsUseCase>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IGetUserPlanLimitFacade, GetUserPlanLimitFacade>();
builder.Services.AddScoped<IUserPlanRepository, UserPlanRepository>();
builder.Services.AddScoped<IPlanLimitRepository, PlanLimitRepository>();
builder.Services.AddScoped<ILimitProvider, Application.Services.LimitProvider>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<Api.HostedServices.PlanLimitsStartupValidator>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
builder.Services.AddScoped<IGetCommunityAudienceFacade, GetCommunityAudienceFacade>();
builder.Services.AddScoped<IGetActiveCommunityMembersFacade, GetActiveCommunityMembersFacade>();
builder.Services.AddScoped<IGetDueEventRemindersFacade, GetDueEventRemindersFacade>();
builder.Services.AddScoped<IPublishNotificationsFacade, PublishNotificationsFacade>();
builder.Services.AddScoped<IGenerateDueEventRemindersFacade, GenerateDueEventRemindersFacade>();
builder.Services.AddScoped<IDeleteExpiredNotificationsFacade, DeleteExpiredNotificationsFacade>();
builder.Services.AddScoped<IGetNotificationPageFacade, GetNotificationPageFacade>();
builder.Services.AddScoped<IGetUnreadNotificationCountFacade, GetUnreadNotificationCountFacade>();
builder.Services.AddScoped<IMarkNotificationReadFacade, MarkNotificationReadFacade>();
builder.Services.AddScoped<IMarkAllNotificationsReadFacade, MarkAllNotificationsReadFacade>();
builder.Services.AddScoped<IDeleteNotificationFacade, DeleteNotificationFacade>();
builder.Services.AddScoped<IGetNotificationPreferencesFacade, GetNotificationPreferencesFacade>();
builder.Services.AddScoped<IUpdateNotificationPreferencesFacade, UpdateNotificationPreferencesFacade>();

builder.Services.AddScoped<IGetNotificationsUseCase, GetNotificationsUseCase>();
builder.Services.AddScoped<IGetUnreadNotificationCountUseCase, GetUnreadNotificationCountUseCase>();
builder.Services.AddScoped<IMarkNotificationReadUseCase, MarkNotificationReadUseCase>();
builder.Services.AddScoped<IMarkAllNotificationsReadUseCase, MarkAllNotificationsReadUseCase>();
builder.Services.AddScoped<IDeleteNotificationUseCase, DeleteNotificationUseCase>();
builder.Services.AddScoped<IGetNotificationPreferencesUseCase, GetNotificationPreferencesUseCase>();
builder.Services.AddScoped<IUpdateNotificationPreferencesUseCase, UpdateNotificationPreferencesUseCase>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork<AppDbContext>>();
builder.Services.AddHttpContextAccessor();



// Database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"));
});

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
        ClockSkew = TimeSpan.Zero,
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["accessToken"];
            return Task.CompletedTask;
        }
    };
});

var app = builder.Build();

// Automatically apply pending database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
   {
       options.SwaggerEndpoint("/openapi/v1.json", "CampusConnect API v1");
   });
}

// Global Exception Handler
app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

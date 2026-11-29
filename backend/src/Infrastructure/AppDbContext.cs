using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Modules.Events.Domain;
using Modules.Users.Domain;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AccountEntity> Account => Set<AccountEntity>();
    public DbSet<UserEntity> User => Set<UserEntity>();
    public DbSet<CommunityEntity> Community => Set<CommunityEntity>();
    public DbSet<CommunityMemberEntity> CommunityMember => Set<CommunityMemberEntity>();
    public DbSet<CommunityInviteEntity> CommunityInvite => Set<CommunityInviteEntity>();
    public DbSet<CommunityPostEntity> CommunityPost => Set<CommunityPostEntity>();
    public DbSet<EventEntity> Event => Set<EventEntity>();
    public DbSet<EventReservationEntity> EventReservation => Set<EventReservationEntity>();
    public DbSet<PlanEntity> Plans => Set<PlanEntity>();
    public DbSet<PlanLimitEntity> PlanLimits => Set<PlanLimitEntity>();
    public DbSet<UserPlanEntity> UserPlans => Set<UserPlanEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();
    public DbSet<NotificationPreferenceEntity> NotificationPreferences => Set<NotificationPreferenceEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<UserEntity>(entity =>
        {
            entity.Property(user => user.Major)
                .HasMaxLength(100);
            entity.Property(user => user.Bio)
                .HasMaxLength(1000);
            entity.Property(user => user.Interests)
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'[]'::jsonb")
                .HasConversion(
                    interests => SerializeInterests(interests),
                    json => DeserializeInterests(json),
                    new ValueComparer<string[]>(
                        (left, right) => (left ?? Array.Empty<string>())
                            .SequenceEqual(right ?? Array.Empty<string>()),
                        interests => (interests ?? Array.Empty<string>())
                            .Aggregate(0, (hash, value) => HashCode.Combine(hash, value.GetHashCode())),
                        interests => (interests ?? Array.Empty<string>()).ToArray()));
        });

        builder.Entity<AccountEntity>()
            .HasIndex(account => account.Username)
            .IsUnique();

        builder.Entity<RefreshTokenEntity>(entity =>
        {
            entity.HasIndex(rt => rt.TokenHash).IsUnique();
            entity.HasIndex(rt => rt.ExpiresAtUtc);
            entity.HasOne(rt => rt.Account)
                .WithMany(account => account.RefreshTokens)
                .HasForeignKey(rt => rt.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EventReservationEntity>()
            .HasIndex(reservation => new { reservation.EventId, reservation.UserId })
            .HasFilter("\"DeletedAt\" IS NULL")
            .IsUnique();

        builder.Entity<CommunityMemberEntity>()
            .HasIndex(member => new { member.CommunityId, member.UserId })
            .HasFilter("\"DeletedAt\" IS NULL")
            .IsUnique();

        builder.Entity<CommunityInviteEntity>(entity =>
        {
            entity.HasIndex(invite => invite.Token).IsUnique();
            entity.HasIndex(invite => new { invite.CommunityId, invite.CreatedAt });
            entity.HasOne(invite => invite.Community)
                .WithMany()
                .HasForeignKey(invite => invite.CommunityId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(invite => invite.CreatedByUser)
                .WithMany()
                .HasForeignKey(invite => invite.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(invite => invite.UsedByUser)
                .WithMany()
                .HasForeignKey(invite => invite.UsedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(invite => invite.UsedByMember)
                .WithMany()
                .HasForeignKey(invite => invite.UsedByMemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CommunityPostEntity>(entity =>
        {
            entity.Property(post => post.Content)
                .HasMaxLength(CommunityPostConstants.ContentMaxLength);

            entity.HasIndex(post => new { post.CommunityId, post.CreatedAt })
                .IsDescending(false, true);

            entity.HasOne(post => post.Community)
                .WithMany()
                .HasForeignKey(post => post.CommunityId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(post => post.AuthorUser)
                .WithMany()
                .HasForeignKey(post => post.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<PlanEntity>(entity =>
        {
            entity.HasIndex(p => p.Code).IsUnique();
            entity.HasIndex(p => p.IsDefault)
                .HasFilter("\"IsDefault\" = TRUE")
                .IsUnique();
        });

        builder.Entity<PlanLimitEntity>(entity =>
        {
            entity.HasIndex(pl => new { pl.PlanId, pl.LimitKey }).IsUnique();
            entity.HasOne(pl => pl.Plan)
                .WithMany(p => p.Limits)
                .HasForeignKey(pl => pl.PlanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<UserPlanEntity>(entity =>
        {
            entity.HasIndex(up => new { up.UserId, up.ValidFrom });
            entity.HasOne(up => up.User)
                .WithMany(u => u.UserPlans)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(up => up.Plan)
                .WithMany()
                .HasForeignKey(up => up.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<NotificationEntity>(entity =>
        {
            entity.Property(notification => notification.Type)
                .HasConversion<string>()
                .HasMaxLength(NotificationConstants.TypeMaxLength);
            entity.Property(notification => notification.Title)
                .HasMaxLength(NotificationConstants.TitleMaxLength);
            entity.Property(notification => notification.Message)
                .HasMaxLength(NotificationConstants.MessageMaxLength);
            entity.Property(notification => notification.DedupeKey)
                .HasMaxLength(NotificationConstants.DedupeKeyMaxLength);

            entity.HasIndex(notification => new
                {
                    notification.RecipientUserId,
                    notification.IsRead,
                    notification.CreatedAt
                })
                .IsDescending(false, false, true);

            entity.HasIndex(notification => new
                {
                    notification.RecipientUserId,
                    notification.DedupeKey
                })
                .IsUnique()
                .HasFilter("\"DedupeKey\" IS NOT NULL");

            entity.HasOne(notification => notification.RecipientUser)
                .WithMany()
                .HasForeignKey(notification => notification.RecipientUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(notification => notification.ActorUser)
                .WithMany()
                .HasForeignKey(notification => notification.ActorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<NotificationPreferenceEntity>(entity =>
        {
            entity.Property(preference => preference.Type)
                .HasConversion<string>()
                .HasMaxLength(NotificationConstants.TypeMaxLength);

            entity.HasIndex(preference => new
                {
                    preference.UserId,
                    preference.Type
                })
                .IsUnique();

            entity.HasOne(preference => preference.User)
                .WithMany()
                .HasForeignKey(preference => preference.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static readonly JsonSerializerOptions ProfileJsonOptions = new(JsonSerializerDefaults.Web);

    private static string SerializeInterests(string[]? interests) =>
        JsonSerializer.Serialize(interests ?? Array.Empty<string>(), ProfileJsonOptions);

    private static string[] DeserializeInterests(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? Array.Empty<string>()
            : JsonSerializer.Deserialize<string[]>(json, ProfileJsonOptions) ?? Array.Empty<string>();
}

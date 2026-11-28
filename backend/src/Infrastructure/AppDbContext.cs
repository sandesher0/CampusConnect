using Microsoft.EntityFrameworkCore;
using Modules.Events.Domain;
using Modules.Users.Domain;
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
    public DbSet<EventEntity> Event => Set<EventEntity>();
    public DbSet<EventReservationEntity> EventReservation => Set<EventReservationEntity>();
    public DbSet<PlanEntity> Plans => Set<PlanEntity>();
    public DbSet<PlanLimitEntity> PlanLimits => Set<PlanLimitEntity>();
    public DbSet<UserPlanEntity> UserPlans => Set<UserPlanEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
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
    }
}

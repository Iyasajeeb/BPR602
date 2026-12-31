using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketak.Domain.Identity;
using Ticketak.Domain.Identity.Sessions;

namespace Ticketak.Infrastructure.Persistence.Configurations.Identity;

public sealed class UserSessionConfiguration
    : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("user_sessions");

        builder.HasKey(session => session.Id);

        builder.Property(session => session.Id)
            .ValueGeneratedNever();

        builder.Property(session => session.UserId)
            .IsRequired();

        builder.Property(session => session.DeviceName);

        builder.Property(session => session.UserAgent);

        builder.Property(session => session.IpAddress);

        builder.Property(session => session.CreatedAtUtc)
            .IsRequired();

        builder.Property(session => session.LastActivityAtUtc)
            .IsRequired();

        builder.Property(session => session.ExpiresAtUtc)
            .IsRequired();

        builder.Property(session => session.RevokedAtUtc);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(session => session.RefreshTokens)
            .WithOne()
            .HasForeignKey("UserSessionId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(session => session.RefreshTokens)
            .HasField("_refreshTokens")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(session => session.UserId)
            .HasDatabaseName("ix_user_sessions_user_id");

        builder.HasIndex(session => session.ExpiresAtUtc)
            .HasDatabaseName("ix_user_sessions_expires_at");
    }
}

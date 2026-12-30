
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketak.Domain.Identity;
using Ticketak.Infrastructure.Identity;

namespace Ticketak.Infrastructure.Persistence.Configurations.Identity;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<User>(user => user.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(user => user.DisplayName)
            .HasColumnName("display_name")
            .IsRequired();

        builder.Property(user => user.Email)
            .HasColumnName("email");

        builder.Property(user => user.PhoneNumber)
            .HasColumnName("phone_number");

        builder.Property(user => user.AccountStatus)
            .HasColumnName("account_status")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(user => user.EmailVerifiedAt)
            .HasColumnName("email_verified_at");

        builder.Property(user => user.PhoneVerifiedAt)
            .HasColumnName("phone_verified_at");

        builder.Ignore(user => user.DomainEvents);

        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasFilter("email IS NOT NULL")
            .HasDatabaseName("ux_users_email");

        builder.HasIndex(user => user.PhoneNumber)
            .IsUnique()
            .HasFilter("phone_number IS NOT NULL")
            .HasDatabaseName("ux_users_phone_number");
    }
}

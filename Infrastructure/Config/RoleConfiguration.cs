using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            // Fixed ids and stamps: random ones make the model differ on every build, which breaks MigrateAsync in EF 9.
            new IdentityRole { Id = "5b1d0b8e-6a3f-4d7c-9a52-0c1f6f1a1001", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "5b1d0b8e-6a3f-4d7c-9a52-0c1f6f1a2001" },
            new IdentityRole { Id = "5b1d0b8e-6a3f-4d7c-9a52-0c1f6f1a1002", Name = "Customer", NormalizedName = "CUSTOMER", ConcurrencyStamp = "5b1d0b8e-6a3f-4d7c-9a52-0c1f6f1a2002" }
        );
    }
}

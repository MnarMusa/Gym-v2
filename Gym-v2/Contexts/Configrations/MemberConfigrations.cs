using Gym_v2.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_v2.Contexts.Configrations
{
    public class MemberConfigration :GymUserConfigurations<Member> , IEntityTypeConfiguration<Member>
    {
        public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedAt")
                .HasColumnType("varchar")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}

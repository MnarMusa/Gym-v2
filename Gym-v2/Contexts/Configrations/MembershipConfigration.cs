using Gym_v2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_v2.Contexts.Configrations
{
    public class MembershipConfigration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        { 
            builder.HasKey(E => E.Id);
            builder.Property(x => x.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        }
    }
}

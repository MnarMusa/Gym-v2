using Gym_v2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_v2.Contexts.Configrations
{
    public class TrainerConfigration : GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasColumnName("HireDate")
                .HasColumnType("varchar")
                .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);

        }
    }
}

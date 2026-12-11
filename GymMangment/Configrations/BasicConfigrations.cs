using GymMangment.Entityes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configrations
{
    public class BasicConfigrations <T> : IEntityTypeConfiguration<T> where T : BaseEntitey

    {
        public void Configure(EntityTypeBuilder<T> builder) 
        {
            builder.HasQueryFilter(x => !x.IsDeleted);

        }
    }
}

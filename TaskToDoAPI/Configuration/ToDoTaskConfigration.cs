using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskToDoAPI.Models;

namespace TaskToDoAPI.Configuration
{
    public class ToDoTaskConfigration : IEntityTypeConfiguration<TaskToDo>
    {
        public void Configure(EntityTypeBuilder<TaskToDo> builder)
        {
            builder.Property(w => w.Name)
                 .IsRequired(true)
                 .HasMaxLength(50);
            builder.Property(w => w.CreatedAt)
                .HasDefaultValue(DateTime.Now);

            builder.Property(w => w.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);



        }
    }
}

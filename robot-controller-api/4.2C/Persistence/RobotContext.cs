using Microsoft.EntityFrameworkCore;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class RobotContext : DbContext
{
    public virtual DbSet<RobotCommand> RobotCommands { get; set; }

    public virtual DbSet<Map> Maps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=sit331;Username=hadizaheer;Password=");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RobotCommand>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("robot_commands");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasColumnType("character varying")
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasColumnType("character varying");

            entity.Property(e => e.IsMoveCommand)
                .HasColumnName("is_move_command");

            entity.Property(e => e.CreatedDate)
                .HasColumnName("created_date")
                .HasColumnType("timestamp without time zone");

            entity.Property(e => e.ModifiedDate)
                .HasColumnName("modified_date")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Map>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("maps");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasColumnType("character varying")
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasColumnType("character varying");

            entity.Property(e => e.Columns)
                .HasColumnName("columns");

            entity.Property(e => e.Rows)
                .HasColumnName("rows");

            entity.Property(e => e.CreatedDate)
                .HasColumnName("created_date")
                .HasColumnType("timestamp without time zone");

            entity.Property(e => e.ModifiedDate)
                .HasColumnName("modified_date")
                .HasColumnType("timestamp without time zone");
        });
    }
}
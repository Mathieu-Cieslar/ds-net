using Microsoft.EntityFrameworkCore;
using DS_WEB_API_2.Models.EntityFramework;

namespace DS_WEB_API_2.Models.EntityFramework;

public class DSContext : DbContext
{
    public DSContext(DbContextOptions<DSContext> options) : base(options) { }

    public DbSet<Logiciel> Logiciels => Set<Logiciel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Logiciel>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.OpenSource).HasDefaultValue(false);
            entity.Property(e => e.Code).HasMaxLength(5).HasColumnType("char(5)");
            entity.Property(e => e.PrixVente).HasColumnType("numeric(10,2)");
            entity.HasIndex(e => e.Code).IsUnique();

            entity.HasData(
                new Logiciel { Id = 1, Code = "WOR19", Nom = "WORD 2019", DateEdition = new DateOnly(2018, 10, 10), Editeur = "Microsoft", OpenSource = false, PrixVente = 99.99m },
                new Logiciel { Id = 2, Code = "EXC19", Nom = "EXCEL 2019", DateEdition = new DateOnly(2018, 11, 11), Editeur = "Microsoft", OpenSource = false, PrixVente = 79.99m },
                new Logiciel { Id = 3, Code = "VST19", Nom = "VISUAL STUDIO 2019 Community", DateEdition = new DateOnly(2019, 5, 1), Editeur = "Microsoft", OpenSource = true, PrixVente = 0m }
            );
        });
    }
}

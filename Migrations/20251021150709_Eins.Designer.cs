using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ZSK.Data;

#nullable disable

namespace ZSK.Migrations
{
    [DbContext(typeof(ZSKContext))]
    [Migration("20251021150709_Eins")]
    partial class Eins
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("ZSK.Models.Tier", b =>
                {
                    b.Property<int>("TierId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("TierId"));

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<decimal>("WertInEuro")
                        .HasColumnType("decimal(18,2)");

                    b.HasKey("TierId");

                    b.ToTable("Tiere");

                    b.HasData(
                        new
                        {
                            TierId = 1,
                            Name = "Kuh",
                            WertInEuro = 2800m
                        },
                        new
                        {
                            TierId = 2,
                            Name = "Schaf",
                            WertInEuro = 650m
                        },
                        new
                        {
                            TierId = 3,
                            Name = "Ziege",
                            WertInEuro = 500m
                        },
                        new
                        {
                            TierId = 4,
                            Name = "Kleine Ziege",
                            WertInEuro = 50m
                        });
                });
#pragma warning restore 612, 618
        }
    }
}

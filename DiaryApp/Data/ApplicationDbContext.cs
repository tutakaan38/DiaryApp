using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DiaryApp.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Adding data entries to our database
            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry { 
                    Id=1,
                    Title="Went Hiking",
                    Content="Went hiking with joe",
                    CreationDate=DateTime.Now
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Walking",
                    Content = "Walking with joe",
                    CreationDate = DateTime.Now
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Went Shopping",
                    Content = "Shopping with kaan",
                    CreationDate = DateTime.Now
                }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                        warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }


        //4 steps to add a table
        //1.Create a model class
        //2.Add DB Set
        //Son iki adım nuget paket yöneticisinde yapılır
        //3.add migration AddDiaryEntryTable
        //4.update database
    }
}

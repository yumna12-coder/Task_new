namespace Task_new.DbContex
{
    using global::Task_new.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;

    namespace Task_new.DbContex
    {
        public class Task_newContex : DbContext


        {
            public Task_newContex(DbContextOptions<Task_newContex> options) : base(options)
            {


            }

            protected override void OnModelCreating(ModelBuilder modelBuilder) {

                base.OnModelCreating(modelBuilder); // Call the base method (parent)

                modelBuilder.Entity<Lookup>()
                    .HasData(
                    // Majorcode = 1
                    new Lookup { Id = 1, MajorCode = 1, MinorCode = 0, Name = "Task Status" },
                        new Lookup { Id = 2, MajorCode = 1, MinorCode = 1, Name = "Initiated" },
                        new Lookup { Id = 3, MajorCode = 1, MinorCode = 2, Name = "In Progress" },
                        new Lookup { Id = 4, MajorCode = 1, MinorCode = 3, Name = "Completed" },
                        new Lookup { Id = 5, MajorCode = 1, MinorCode = 4, Name = "Cancelled" }
                       
                        



                    );

                modelBuilder.Entity<User>().HasIndex(x => x.UserName).IsUnique();
                modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();



            }


           

            public DbSet<User> Users { get; set; }
            public DbSet<Task> Tasks { get; set; }
            public DbSet<Lookup> Lookups { get; set; }


        }
    }

}

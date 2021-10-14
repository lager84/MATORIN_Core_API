using Microsoft.EntityFrameworkCore;

namespace MATORIN_Core_API.Models
{
    public class KvorumContext : DbContext
    {
        public KvorumContext(DbContextOptions<KvorumContext> options)
           : base(options)
        {
        }

        

        //Версия 2

        public DbSet<V2.LoginSecond_Result> LoginSecond_Result { get; set; }
        public DbSet<V2.Send_Mail_To_Responsibles> Send_Mail_To_Responsibles { get; set; }
        public DbSet<V2.REQUEST> REQUEST { get; set; }
        public DbSet<V2.PER_SCORE> PER_SCORE { get; set; }
        public DbSet<V2.GetCommentsById_Result> GetCommentsById_Result { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<V2.GetCommentsById_Result>(entity =>
            {
                entity.HasNoKey();

            }
           );

            modelBuilder.Entity<V2.Send_Mail_To_Responsibles>(entity =>
            {
                entity.HasNoKey();

            }
           );

        }
    }

    
    }

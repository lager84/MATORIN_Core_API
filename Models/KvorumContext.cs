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
       
        


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           


            
        }
    }

    
    }

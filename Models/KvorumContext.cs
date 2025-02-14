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
        public DbSet<V2.OBJECT> OBJECT { get; set; }
        public DbSet<V2.GetCommentsById_Result> GetCommentsById_Result { get; set; }

        public DbSet<V2.Insert_Room> Insert_Room { get; set; }
        public DbSet<V2.INSERT_PER_SCORE_test> INSERT_PER_SCORE_test { get; set; }
        public DbSet<V2.UPDATE_OR_INSERT_INDIVIDUAL> UPDATE_OR_INSERT_INDIVIDUAL { get; set; }

        public DbSet<V2.sp_CreateBitrixAccount> sp_CreateBitrixAccount { get; set; }

        public DbSet<V2.GetRequests_by_Role_Result> GetRequests_by_Role_Result { get; set; }

        public DbSet<V2.GET_RESPONSIBLES_BY_GROUP> GET_RESPONSIBLES_BY_GROUP { get; set; }

        public DbSet<V2.sntComment> sntComment { get; set; }

        public DbSet<V2.REQUEST_STATUS_FILE> REQUEST_STATUS_FILE { get; set; }

        public DbSet<V2.REQUEST_COMMENT_Prof> REQUEST_COMMENT { get; set; }

        public DbSet<V2.GetCommentsById> GetCommentsById { get; set; }

        public DbSet<V2.insert_HISTORY_LOG> insert_HISTORY_LOG { get; set; }

        public DbSet<V2.SaveHFile> SaveHFile { get; set; }

        public DbSet<V2.UpdateMobileRequest> UpdateMobileRequest { get; set; }

        public DbSet<V2.sp_Get_object_by_LC_for_pass> sp_Get_object_by_LC_for_pass { get; set; }

        public DbSet<V2.GetCommentFilesRaport> GetCommentFilesRaport { get; set; }
















        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<V2.GetCommentsById_Result>(entity =>
            {
                entity.HasNoKey();

            }
           );

            modelBuilder.Entity<V2.GetCommentFilesRaport>(entity =>
            {
                entity.HasNoKey();

            }
          );

            modelBuilder.Entity<V2.sp_Get_object_by_LC_for_pass>(entity =>
            {
                entity.HasNoKey();

            }
          );

            modelBuilder.Entity<V2.Send_Mail_To_Responsibles>(entity =>
            {
                entity.HasNoKey();

            }
           );

            modelBuilder.Entity<V2.INSERT_PER_SCORE_test> (entity =>
            {
                entity.HasNoKey();

            }
          );

            modelBuilder.Entity<V2.Insert_Room>(entity =>
            {
                entity.HasNoKey();

            }
          );

            modelBuilder.Entity<V2.UPDATE_OR_INSERT_INDIVIDUAL>(entity =>
            {
                entity.HasNoKey();

            }
       );
            modelBuilder.Entity<V2.sp_CreateBitrixAccount>(entity =>
            {
                entity.HasNoKey();

            }
     );
            modelBuilder.Entity<V2.GET_RESPONSIBLES_BY_GROUP>(entity =>
            {
                entity.HasNoKey();

            }
     );
            modelBuilder.Entity<V2.GetCommentsById>(entity =>
            {
                entity.HasNoKey();

            }
    );

        }
    }

    
    }

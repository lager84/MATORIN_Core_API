using Microsoft.EntityFrameworkCore;

namespace MATORIN_Core_API.Models
{
    public class TestDBContext : DbContext
    {
        public TestDBContext(DbContextOptions<TestDBContext> options)
           : base(options)
        {
        }

        public DbSet<sp_QUICK_API_auth_prof_Result> sp_QUICK_API_auth_prof_Result { get; set; }
        public DbSet<usp_QUICK_API_get_requests_prof_Result> usp_QUICK_API_get_requests_prof_Result { get; set; }
        public DbSet<sp_QUICK_API_get_prof_services_by_request_Result> sp_QUICK_API_get_prof_services_by_request_Result { get; set; }
        public DbSet<usp_QUICK_API_get_mp_services_prof_Result> usp_QUICK_API_get_mp_services_prof_Result { get; set; }
        public DbSet<sp_QUICK_API_get_mp_service_images_Result> sp_QUICK_API_get_mp_service_images_Result { get; set; }
        public DbSet<sp_QUICK_API_get_room_types_Result> sp_QUICK_API_get_room_types_Result { get; set; }
        public DbSet<usp_QUICK_API_edit_request_prof_Result> usp_QUICK_API_edit_request_prof_Result { get; set; }
        public DbSet<usp_QUICK_API_add_service_prof_Result> usp_QUICK_API_add_service_prof_Result { get; set; }
        public DbSet<usp_QUICK_API_add_request_prof_Result> usp_QUICK_API_add_request_prof_Result { get; set; }
        public DbSet<UsersExecApi> UsersExecApi { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<usp_QUICK_API_add_service_prof_Result>(entity =>
            {
                entity.HasNoKey();
            
            }
            );

           

            //modelBuilder.Entity<sp_QUICK_API_get_prof_services_by_request_Result>(entity =>
            //{
            //    entity.HasNoKey();

            //}
            //);
        }
    }

    
    }

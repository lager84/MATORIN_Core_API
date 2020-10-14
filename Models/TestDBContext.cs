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

        //Версия 2

        public DbSet<V2.sp_QUICK_API_auth_prof_Result> sp_QUICK_API_auth_prof_Result_v2 { get; set; }
        public DbSet<V2.usp_QUICK_API_get_requests_prof_Result> usp_QUICK_API_get_requests_prof_Result_v2 { get; set; }
        public DbSet<V2.sp_QUICK_API_get_prof_services_by_request_Result> sp_QUICK_API_get_prof_services_by_request_Result_v2 { get; set; }
        public DbSet<V2.usp_QUICK_API_get_mp_services_prof_Result> usp_QUICK_API_get_mp_services_prof_Result_v2 { get; set; }
        public DbSet<V2.sp_QUICK_API_get_mp_service_images_Result> sp_QUICK_API_get_mp_service_images_Result_v2 { get; set; }
        public DbSet<V2.sp_QUICK_API_get_room_types_Result> sp_QUICK_API_get_room_types_Result_v2 { get; set; }
        public DbSet<V2.usp_QUICK_API_edit_request_prof_Result> usp_QUICK_API_edit_request_prof_Result_v2 { get; set; }
        public DbSet<V2.usp_QUICK_API_add_service_prof_Result> usp_QUICK_API_add_service_prof_Result_v2 { get; set; }
        public DbSet<V2.usp_QUICK_API_add_request_prof_Result> usp_QUICK_API_add_request_prof_Result_v2 { get; set; }
        public DbSet<V2.sp_QUICK_API_new_master_suppreq_add_NEW> sp_QUICK_API_new_master_suppreq_add_NEW { get; set; }
        public DbSet<V2.sp_QUICK_API_new_slave_suppreq_add_NEW> sp_QUICK_API_new_slave_suppreq_add_NEW { get; set; }
        public DbSet<V2.sp_QUICK_API_get_room_by_token_Result> sp_QUICK_API_get_room_by_token_Result { get; set; }
        public DbSet<V2.usp_QUICK_API_get_requests_master_suppreq_prof_Result> usp_QUICK_API_get_requests_master_suppreq_prof_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_get_prof_services_by_master_suppreq_request_Result> sp_QUICK_API_get_prof_services_by_master_suppreq_request_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_new_slave_suppreq_edit_Result> sp_QUICK_API_new_slave_suppreq_edit_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_Delete_Services_For_SupRequest> sp_QUICK_API_Delete_Services_For_SupRequest { get; set; }
        public DbSet<V2.usp_QUICK_API_change_suppreq_status_prof> usp_QUICK_API_change_suppreq_status_prof { get; set; }

        



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<usp_QUICK_API_add_service_prof_Result>(entity =>
            {
                entity.HasNoKey();
            
            }
            );

            //Версия 2

            modelBuilder.Entity<V2.sp_QUICK_API_new_slave_suppreq_add_NEW>(entity =>
            {
                entity.HasNoKey();

            }
           );

            modelBuilder.Entity<V2.usp_QUICK_API_add_service_prof_Result>(entity =>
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

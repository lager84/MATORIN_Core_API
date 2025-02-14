using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using NLog.Extensions.Logging;
using System;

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
       
        //usp_Insert_Tinkoff_Pay_Request
        public DbSet<V2.usp_Insert_Tinkoff_Pay> usp_Insert_Tinkoff_Pay { get; set; }
        public DbSet<V2.sp_QUICK_API_get_Inddata_Result> sp_QUICK_API_get_Inddata_Result { get; set; }


        public DbSet<V2.sp_QUICK_API_get_accounts_by_device_Result> sp_QUICK_API_get_accounts_by_device_Result { get; set; }


        public DbSet<V2.sp_QUICK_API_Get_object_Result> sp_QUICK_API_Get_object_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_get_news_feed_Result> sp_QUICK_API_get_news_feed_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_show_news_Result> sp_QUICK_API_show_news_Result { get; set; }
        public DbSet<V2.usp_QUICK_API_new_fcm_token> usp_QUICK_API_new_fcm_token { get; set; }
        public DbSet<V2.sp_QUICK_API_get_meter_list_ub> sp_QUICK_API_get_meter_list_ub { get; set; }
        public DbSet<V2.sp_QUICK_API_meter_value_add_ub> sp_QUICK_API_meter_value_add_ub { get; set; }
        public DbSet<V2.sp_QUICK_API_Get_accural_payments> sp_QUICK_API_Get_accural_payments { get; set; }
        public DbSet<V2.sp_QUICK_API_Get_bank_payments> sp_QUICK_API_Get_bank_payments { get; set; }
        public DbSet<V2.sp_QUICK_API_get_shopID> sp_QUICK_API_get_shopID { get; set; }
        public DbSet<V2.usp_Insert_Tinkoff_Pay_Request> usp_Insert_Tinkoff_Pay_Request { get; set; }
        public DbSet<V2.sp_QUICK_API_get_mp_directions> sp_QUICK_API_get_mp_directions { get; set; }
        public DbSet<V2.sp_QUICK_API_get_mp_suppliers> sp_QUICK_API_get_mp_suppliers { get; set; }
        public DbSet<V2.sp_QUICK_API_get_mp_services> sp_QUICK_API_get_mp_services { get; set; }
        public DbSet<V2.Services_image> sp_QUICK_API_get_mp_service_images { get; set; }
        public DbSet<V2.sp_QUICK_API_new_master_suppreq_add> sp_QUICK_API_new_master_suppreq_add { get; set; }
        public DbSet<V2.sp_QUICK_API_get_request_list3> sp_QUICK_API_get_request_list3 { get; set; }
        public DbSet<V2.usp_QUICK_API_GET_REQUEST> usp_QUICK_API_GET_REQUEST { get; set; }
        public DbSet<V2.usp_QUICK_API_change_suppreq_status> usp_QUICK_API_change_suppreq_status { get; set; }
        public DbSet<V2.sp_QUICK_API_get_supp_shopID> sp_QUICK_API_get_supp_shopID { get; set; }
        public DbSet<V2.sp_QUICK_API_new_request_add2> sp_QUICK_API_new_request_add2 { get; set; }
        public DbSet<V2.sp_QUICK_API_get_profile> sp_QUICK_API_get_profile { get; set; }
        public DbSet<V2.sp_QUICK_API_get_request_Result> sp_QUICK_API_get_request_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_auth_Result> sp_QUICK_API_auth_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_del_account_by_id_Result> sp_QUICK_API_del_account_by_id_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_new_master_pass_add_Result> sp_QUICK_API_new_master_pass_add_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_new_slave_pass_add_Result> sp_QUICK_API_new_slave_pass_add_Result { get; set; }
        public DbSet<V2.sp_Send_Mail_New_Pass_Request_Result> sp_Send_Mail_New_Pass_Request_Result { get; set; }
        public DbSet<V2.sp_QUICK_API_update_profile_Result> sp_QUICK_API_update_profile_Result { get; set; }
        public DbSet<V2.usp_QUICK_API_del_photo> usp_QUICK_API_del_photo { get; set; }
        public DbSet<V2.sp_QUICK_API_set_request_status> sp_QUICK_API_set_request_status { get; set; }
        public DbSet<V2.sp_QUICK_API_request_change_status_autopilot> sp_QUICK_API_request_change_status_autopilot { get; set; }
        public DbSet<V2.sp_QUICK_API_get_accounts_by_device_Result1> sp_QUICK_API_get_accounts_by_device_Result1 { get; set; }
        public DbSet<V2.sp_QUICK_API_get_responsible_id_Cli> sp_QUICK_API_get_responsible_id_Cli { get; set; }
        public DbSet<V2.sp_QUICK_API_get_responsible_id_TO> sp_QUICK_API_get_responsible_id_TO { get; set; }
        public DbSet<V2.sp_QUICK_API_get_search> sp_QUICK_API_get_search { get; set; }

        public DbSet<V2.sp_QUICK_API_get_pass_Result> sp_QUICK_API_get_pass_Result { get; set; }

        public DbSet<V2.MOBILE_FILES> MOBILE_FILES { get; set; }

        public DbSet<V2.sp_QUICK_API_insert_comment_prof> sp_QUICK_API_insert_comment_prof { get; set; }

        public DbSet<V2.MOBILE_MASTER_SUPPREQ> MOBILE_MASTER_SUPPREQ { get; set; }

        








        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<usp_QUICK_API_add_service_prof_Result>(entity =>
            {
                entity.HasNoKey();

            }
            );

            //Версия 2


            modelBuilder.Entity<V2.sp_QUICK_API_get_mp_suppliers>(entity =>
            {
                entity.HasNoKey();

            }
            );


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

            modelBuilder.Entity<V2.sp_QUICK_API_show_news_Result>(entity =>
            {
                entity.HasNoKey();

            }
         );

            modelBuilder.Entity<V2.usp_QUICK_API_new_fcm_token>(entity =>
            {
                entity.HasNoKey();

            }
         );

            modelBuilder.Entity<V2.sp_QUICK_API_meter_value_add_ub>(entity =>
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

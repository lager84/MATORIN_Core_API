using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class GetRequests_by_Role_Result
    {
        [Key]
        public string REQUEST_ID { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public Nullable<int> LOG_IN_ID { get; set; }
        public Nullable<int> CLIENT_ID { get; set; }
        public Nullable<System.DateTime> DONE_DATE { get; set; }
        public string FIRST_NAME { get; set; }
        public string OBJECT_ADRESS { get; set; }
        public Nullable<int> OBJECT_ID { get; set; }
        public string CR_DATE { get; set; }
        public Nullable<int> INDIVIDUAL_ID { get; set; }
        public string PAYMENT { get; set; }
        public string REQUEST_TEXT { get; set; }
        public Nullable<bool> EMERGENCY_TREATMENT { get; set; }
        public string ACCOUNT_NAME { get; set; }
        public Nullable<int> SPECIALIS_ID { get; set; }
        public Nullable<int> RESPONSIBLE_ID { get; set; }
        public string RESPONSIBLE_NAME { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ROOM_TYPE { get; set; }
        public Nullable<int> ROOM_TYPE_ID { get; set; }
        public string REQUEST_TYPE { get; set; }
        public string PLAN_END_DATE { get; set; }
        public string STATUS { get; set; }
        public Nullable<int> STATUS_ID { get; set; }
        public string REQUEST_COMMENT { get; set; }
        public Nullable<bool> CLICK_SUPERDISP { get; set; }
        public Nullable<bool> CLICK_DISP { get; set; }
        public Nullable<bool> CLICK_MANAGER { get; set; }
        public Nullable<bool> CLICK_SUPPDISP { get; set; }
        public Nullable<bool> CLICK_RESP { get; set; }
    }

    public class GetRequests_by_Role_param
    {
        public string lg { get; set; }
        public string role { get; set; }
        public string all { get; set; }

    }
    public class GetRequests_by_Role_root
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public GetRequests_by_Role_Result[] REQUESTS { get; set; }
        public string Result { get; set; }


    }
}
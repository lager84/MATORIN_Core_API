using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_get_requests_master_suppreq_prof_Result
    {
        public string OBJECT_NAME { get; set; }
        public Nullable<int> OBJECT_ID { get; set; }
        [Key]
        public long ID { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public string TOKENID { get; set; }
        public string LOGIN { get; set; }
        public string GUID { get; set; }
        public string STATUS_ID { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public string PAYMENT_SUMM { get; set; }
        public string PAYED { get; set; }
        public string SUPPLIER { get; set; }
        public string COMMENTS { get; set; }
        public string CUSTOM { get; set; }
        public Nullable<System.DateTime> WORKDATE { get; set; }
        public Nullable<System.TimeSpan> WORKBEGIN { get; set; }
        public Nullable<System.TimeSpan> WORKEND { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public Nullable<int> RESPONSIBLE_ID { get; set; }
        public Nullable<int> SPECIALIST_ID { get; set; }
        public Nullable<bool> REQUEST_TYPE { get; set; }
        public Nullable<bool> CLICK_SUPERDISP { get; set; }
        public Nullable<bool> CLICK_DISP { get; set; }
        public Nullable<bool> CLICK_RESP { get; set; }
        public Nullable<bool> CLICK_SUPPDISP { get; set; }
        public Nullable<bool> CLICK_MANAGER { get; set; }
        public string ICON { get; set; }
        public string DESCRIPTION { get; set; }
        public string Entrance_Tex { get; set; }
        public string Floor_Tex { get; set; }
        public string H_COMMNET_FILE_END { get; set; }
        public string REQUEST_COMMENT_END { get; set; }
    }

    public partial class sp_QUICK_API_get_prof_services_by_master_suppreq_request_Result
    {
        [Key]
        public long ID { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_COUNT { get; set; }
        public string SERVICE_END_COST { get; set; }
        public string SERVICE_PERCENT { get; set; }
        public string SERVICE_SHOP_ID { get; set; }
        public string SERVICE_COMMENT { get; set; }
        public string SERVICE_CUSTOM { get; set; }
        public Nullable<System.DateTime> DATESTAMP { get; set; }
        public string MASTER_GUID { get; set; }
        public Nullable<long> MASTER_ID { get; set; }
        
    }


    public class usp_QUICK_API_get_requests_prof_Result
    {
        [Key]
        public int REQUEST_ID { get; set; }
        [ForeignKey("REQUEST_ID")]
        public string MOBILE_NUMBER { get; set; }
        public Nullable<int> STATUS_ID { get; set; }
        public string STATUS { get; set; }
        public Nullable<System.DateTime> CR_DATE { get; set; }
        public string REQUEST_TEXT { get; set; }
        public string ATRIBUTE { get; set; }
        public Nullable<int> SERVICE_QUANTITY { get; set; }
        public Nullable<System.DateTime> DATETIME_TOWORK { get; set; }
        public Nullable<System.DateTime> WORKING_TIME { get; set; }
        public Nullable<bool> EMERGENCY_TREATMENT { get; set; }
        public Nullable<System.DateTime> ACCEPTABLE_DATETIME { get; set; }
        public Nullable<System.DateTime> REQUEST_DONE_TIME { get; set; }
        public string PAYMENT { get; set; }
        public Nullable<int> LOG_IN_ID { get; set; }
        public Nullable<int> DELIVERY_TYPE_ID { get; set; }
        public Nullable<int> VALUATION_ID { get; set; }
        public Nullable<System.DateTime> PLAN_END_DATE { get; set; }
        public Nullable<System.TimeSpan> PLAN_END_TIME { get; set; }
        public Nullable<System.DateTime> PROF_PLAN_END_DATE { get; set; }
        public Nullable<System.TimeSpan> PROF_PLAN_END_TIME { get; set; }
        public Nullable<System.DateTime> PROF_DATE_TOWORK { get; set; }
        public Nullable<System.TimeSpan> PROF_TIME_TOWORK { get; set; }
        public Nullable<System.DateTime> PROF_END_DATE { get; set; }
        public Nullable<System.TimeSpan> PROF_END_TIME { get; set; }
        public Nullable<int> INDIVIDUAL_ID { get; set; }
        public string INDIVIDUAL_NAME { get; set; }
        public string RATING_COMMENT { get; set; }
        public string R_CANCEL_COMMENT { get; set; }
        public string TOTAL_COST { get; set; }
        public string Urgency { get; set; }
        public string UrgencyTitle { get; set; }
        public Nullable<int> R_NUMBER { get; set; }
        public string ADRESS { get; set; }
        public Nullable<int> CLIENT_ID { get; set; }
        public Nullable<int> DOC_ID { get; set; }
        public Nullable<int> SPECIALIS_ID { get; set; }
        public Nullable<int> ROOM_COUNT { get; set; }
        public Nullable<System.DateTime> DATESTAMP { get; set; }
        public Nullable<int> ROOM_T { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string NUMBER { get; set; }
        public Nullable<int> OBJECT_ID { get; set; }
        public Nullable<System.DateTime> COMFORDATE { get; set; }
        public Nullable<System.TimeSpan> COM_TIME_FROM { get; set; }
        public Nullable<System.TimeSpan> COM_TIME_TO { get; set; }
        public Nullable<System.DateTime> OK_DATE { get; set; }
        public Nullable<System.TimeSpan> OK_TIME_S { get; set; }
        public Nullable<System.TimeSpan> OK_TIME_E { get; set; }
        public Nullable<System.DateTime> DONE_DATE { get; set; }
        public Nullable<int> SERVICE_GROUP_ID { get; set; }
        public string pay_guid { get; set; }
        public string SLA { get; set; }
        public Nullable<int> RESPONSIBLE_ID { get; set; }
        public string OBJECT_ADRESS { get; set; }
        public Nullable<int> ROOM_ID { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ENTRANCE { get; set; }
        public string FLOOR { get; set; }
        public Nullable<int> ROOM_TYPE_ID { get; set; }
        public string ROOM_TYPE { get; set; }
        public string DESC_FILES_STATUS { get; set; }
        public string DESC_TEXT_STATUS { get; set; }
        public string ROOM_GUID { get; set; }
        public string FILES { get; set; }
        public string REQUEST_ROLE { get; set; }
        public string REQUEST_COMMENT { get; set; }
        public Nullable<System.DateTime> COMMENT_DATETIME { get; set; }

    }

    public class Params_get_requests_prof
    {
        [Required]
        public string tokenID { get; set; }
        public string STATUS_ID { get; set; }
        public string Rid { get; set; }
        public string RQGuid { get; set; }
    }

    public class Rootobject_get_requests_prof
    {
        public Resultdata_get_requests_prof ResultData { get; set; }
    }

    public class Resultdata_get_requests_prof
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public REQUEST__get_requests_prof[] REQUESTS { get; set; }
        public REQUEST__get_suppreq_prof[] SUPPREQUESTS { get; set; }
        public string Result { get; set; }
    }

    public class REQUEST__get_suppreq_prof
    {
        public string OBJECT_NAME { get; set; }
        public Nullable<int> OBJECT_ID { get; set; }
        public long ID { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public string TOKENID { get; set; }
        public string LOGIN { get; set; }
        public string GUID { get; set; }
        public string STATUS_ID { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public Files_url[] FILES_ARR { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public string PAYMENT_SUMM { get; set; }
        public string PAYED { get; set; }
        public string SUPPLIER { get; set; }
        public SUPPREQ_SERVICES_get_requests_prof[] SUPPREQUEST_SERVICES { get; set; }
        public string COMMENTS { get; set; }
        public string CUSTOM { get; set; }
        public string WORKDATE { get; set; }
        public string WORKBEGIN { get; set; }
        public string WORKEND { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string OBJECT_ID1 { get; set; }
        public Nullable<int> RESPONSIBLE_ID { get; set; }
        public Nullable<int> SPECIALIST_ID { get; set; }
        public Nullable<bool> REQUEST_TYPE { get; set; }
        public Nullable<bool> CLICK_SUPERDISP { get; set; }
        public Nullable<bool> CLICK_DISP { get; set; }
        public Nullable<bool> CLICK_RESP { get; set; }
        public Nullable<bool> CLICK_SUPPDISP { get; set; }
        public Nullable<bool> CLICK_MANAGER { get; set; }
        public string ICON { get; set; }
        public string TYPE_ID { get; set; }
        public string TYPE { get; set; }
        public string DESCRIPTION { get; set; }
        public string Entrance_Tex { get; set; }
        public string Floor_Tex { get; set; }
        public string H_COMMNET_FILE_END { get; set; }
        public REQUEST_STATUS_FILE_CLOSE[] H_COMMNET_FILE_END_ARR { get; set; }
        public string REQUEST_COMMENT_END { get; set; }

    }

    public class SUPPREQ_SERVICES_get_requests_prof
    {
        public long ID { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_COUNT { get; set; }
        public string SERVICE_END_COST { get; set; }
        public string SERVICE_PERCENT { get; set; }
        public string SERVICE_SHOP_ID { get; set; }
        public string SERVICE_COMMENT { get; set; }
        public string SERVICE_CUSTOM { get; set; }
        public string DATESTAMP { get; set; }
        public string MASTER_GUID { get; set; }
        public Nullable<long> MASTER_ID { get; set; }
        public string SERVICE_GUID1 { get; set; }
    }

    public class REQUEST__get_requests_prof
    {
        public string ACCEPTABLE_DATETIME { get; set; }
        public string ADRESS { get; set; }
        public string ATRIBUTE { get; set; }
        public string CLIENT_ID { get; set; }
        public string COMFORDATE { get; set; }
        public string COM_TIME_FROM { get; set; }
        public string COM_TIME_TO { get; set; }
        public string CR_DATE { get; set; }
        public string DATESTAMP { get; set; }
        public string DATETIME_TOWORK { get; set; }
        public string DELIVERY_TYPE_ID { get; set; }
        public string DESC_FILES_STATUS { get; set; }
        public REQUEST_STATUS_FILE_CLOSE[] DESC_FILES_STATUS_ARR { get; set; }
        public string DESC_TEXT_STATUS { get; set; }
        public string DOC_ID { get; set; }
        public string DONE_DATE { get; set; }
        public string EMERGENCY_TREATMENT { get; set; }
        public string ENTRANCE { get; set; }
        public string FILES { get; set; }
        public Files_url[] FILES_ARR { get; set; }
        public string FLOOR { get; set; }
        public string INDIVIDUAL_ID { get; set; }
        public string INDIVIDUAL_NAME { get; set; }
        public string LOG_IN_ID { get; set; }
        [ForeignKey("REQUEST_ID")]
        public string MOBILE_NUMBER { get; set; }
        public string NUMBER { get; set; }
        public string OBJECT_ADRESS { get; set; }
        public string OBJECT_ID { get; set; }
        public string OK_DATE { get; set; }
        public string OK_TIME_E { get; set; }
        public string OK_TIME_S { get; set; }
        public string PAYMENT { get; set; }
        public string PAY_GUID { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string PLAN_END_DATE { get; set; }
        public string PLAN_END_TIME { get; set; }
        public string RATING_COMMENT { get; set; }
        public string REQUEST_DONE_TIME { get; set; }
        [Key]
        public string REQUEST_ID { get; set; }
        public string REQUEST_ROLE { get; set; }
        public REQUEST_SERVICES_get_requests_prof[] REQUEST_SERVICES { get; set; }
        public string REQUEST_TEXT { get; set; }
        public string RESPONSIBLE_ID { get; set; }
        public string ROOM_COUNT { get; set; }
        public string ROOM_GUID { get; set; }
        public string ROOM_ID { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ROOM_T { get; set; }
        public string ROOM_TYPE { get; set; }
        public string ROOM_TYPE_ID { get; set; }
        public string R_CANCEL_COMMENT { get; set; }
        public string R_NUMBER { get; set; }
        public string SERVICE_GROUP_ID { get; set; }
        public string SERVICE_QUANTITY { get; set; }
        public string SLA { get; set; }
        public string SPECIALIS_ID { get; set; }
        public string STATUS { get; set; }
        public string STATUS_ID { get; set; }
        public string TOTAL_COST { get; set; }
        public string Urgency { get; set; }
        public string UrgencyTitle { get; set; }
        public string VALUATION_ID { get; set; }
        public string WORKING_TIME { get; set; }
        public string PROF_PLAN_END_DATE { get; set; }
        public string PROF_PLAN_END_TIME { get; set; }
        public string PROF_DATE_TOWORK { get; set; }
        public string PROF_TIME_TOWORK { get; set; }
        public string PROF_END_DATE { get; set; }
        public string PROF_END_TIME { get; set; }
        public string REQUEST_COMMENT { get; set; }
        public string COMMENT_DATETIME { get; set; }
        public string TYPE_ID { get; set; }
        public string TYPE { get; set; }

    }

    public class Files_url
    {
        public string URL_FILES { get; set; }
        public string PREVIEW {get; set;}
    }

    public class REQUEST_STATUS_FILE_CLOSE
    {
        public string URL_FILES { get; set; }
        public string PREVIEW { get; set; }
    }

    public class REQUEST_SERVICES_get_requests_prof
    {
        public string COST { get; set; }
        public string P_SERVICE_ID { get; set; }
        public string QUANTITY { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_PROJECT { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SUPPLIER_GUID { get; set; }
    }


}

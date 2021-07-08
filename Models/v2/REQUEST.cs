using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class REQUEST
    {
        [Key]
        public int REQUEST_ID { get; set; }
        public string REQUEST_STATUS { get; set; }
        public System.DateTime? CR_DATE { get; set; }
        public string REQUEST_TEXT { get; set; }
        public string ATRIBUTE { get; set; }
        public int? SERVICE_QUANTITY { get; set; }
        public System.DateTime? DATETIME_TOWORK { get; set; }
        public System.DateTime? WORKING_TIME { get; set; }
        public bool? EMERGENCY_TREATMENT { get; set; }
        public System.DateTime? ACCEPTABLE_DATETIME { get; set; }
        public System.DateTime? REQUEST_DONE_TIME { get; set; }
        public string PAYMENT { get; set; }
        public int? LOG_IN_ID { get; set; }
        public int? DELIVERY_TYPE_ID { get; set; }
        public int? STATUS_ID { get; set; }
        public int? VALUATION_ID { get; set; }
        public System.DateTime? PLAN_END_DATE { get; set; }
        public System.TimeSpan? PLAN_END_TIME { get; set; }
        public int? INDIVIDUAL_ID { get; set; }
        public string INDIVIDUAL_NAME { get; set; }
        public string RATING_COMMENT { get; set; }
        public string R_CANCEL_COMMENT { get; set; }
        public string TOTAL_COST { get; set; }
        public int? R_NUMBER { get; set; }
        public string ADRESS { get; set; }
        public int? CLIENT_ID { get; set; }
        public int? DOC_ID { get; set; }
        public int? SPECIALIS_ID { get; set; }
        public int? ROOM_COUNT { get; set; }
        public System.DateTime? DATESTAMP { get; set; }
        public int? ROOM_T { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string NUMBER { get; set; }
        public string SCORE_GUID { get; set; }
        public int? OBJECT_ID { get; set; }
        public System.DateTime? COMFORDATE { get; set; }
        public System.TimeSpan? COM_TIME_FROM { get; set; }
        public System.TimeSpan? COM_TIME_TO { get; set; }
        public System.DateTime? OK_DATE { get; set; }
        public System.TimeSpan? OK_TIME_S { get; set; }
        public System.TimeSpan? OK_TIME_E { get; set; }
        public System.DateTime? DONE_DATE { get; set; }
        public int? SERVICE_GROUP_ID { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public string pay_guid { get; set; }
        public string SLA { get; set; }
        public int? RESPONSIBLE_ID { get; set; }
        public System.DateTime? PROF_PLAN_END_DATE { get; set; }
        public System.TimeSpan? PROF_PLAN_END_TIME { get; set; }
        public System.DateTime? PROF_DATE_TOWORK { get; set; }
        public System.TimeSpan? PROF_TIME_TOWORK { get; set; }
        public System.DateTime? PROF_END_DATE { get; set; }
        public System.TimeSpan? PROF_END_TIME { get; set; }
        public bool? REQUEST_TYPE { get; set; }
        public string WORK_KIND { get; set; }
        public bool? CLICK_SUPERDISP { get; set; }
        public bool? CLICK_DISP { get; set; }
        public bool? CLICK_RESP { get; set; }
        public bool? CLICK_SUPPDISP { get; set; }
        public bool? CLICK_MANAGER { get; set; }

    }
}
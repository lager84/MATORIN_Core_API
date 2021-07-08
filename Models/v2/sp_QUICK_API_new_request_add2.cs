using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_request_add2
    {
        public string NUMBER { get; set; }
        [Key]
        public long id { get; set; }
        public string GUID { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string WORK_CAT { get; set; }
        public string WORK_KIND { get; set; }
        public string WORK_DESCR { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public DateTime? CRDATE { get; set; }
        public string CANCELCOMMENT { get; set; }
        public string WORK_FAULT { get; set; }
        public DateTime? WORKDATE { get; set; }
        public TimeSpan? WORKBEGIN { get; set; }
        public TimeSpan? WORKEND { get; set; }
        public string DESTINATION { get; set; }
        public bool? REQUEST_TYPE { get; set; }
        public bool? CLICK_SUPERDISP { get; set; }
        public bool? CLICK_DISP { get; set; }
        public bool? CLICK_RESP { get; set; }
        public bool? CLICK_SUPPDISP { get; set; }
        public bool? CLICK_MANAGER { get; set; }
    }

    public class sp_QUICK_API_new_request_add2_param
    {
            public string  tokenID { get; set; } 
            public string SPECIALIST_ID { get; set; }
            public string  phone_number { get; set; } 
            public string  description { get; set; } 
            public string  work_kind { get; set; } 
            public string  files { get; set; } 
            public string  workdate { get; set; } 
            public string  workbegin { get; set; } 
            public string  workend { get; set; } 
            public string  destination { get; set; }
    }

    public class Rootobject_new_request_add2
    {
        public ResultData_new_request_add2 ResultData { get; set; }
    }

    public class ResultData_new_request_add2
    {


        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string NUMBER { get; set; }
        public string ID { get; set; }
        public string GUID { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string WORK_KIND { get; set; }
        public string WORK_DESCR { get; set; }
        public string COMMENT { get; set; }
        public string CRDATE { get; set; }


    }

}
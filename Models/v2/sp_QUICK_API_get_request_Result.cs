using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_request_Result
    {
        [Key]
        public long ID { get; set; }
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
        public int? CRDATE { get; set; }
        public string CANCELCOMMENT { get; set; }
        public string WORK_FAULT { get; set; }
        public DateTime? WORKDATE { get; set; }
        public TimeSpan? WORKBEGIN { get; set; }
        public TimeSpan? WORKEND { get; set; }
        public string DESTINATION { get; set; }
        public long? STATUS_ID { get; set; }
        public string STATUS_GUID { get; set; }
        public string STATUS_NAME { get; set; }
    }

    public class sp_QUICK_API_get_request_Result_param
    {
        public string tokenID{get; set;} 
        public string id{get; set;} 
        public string cancel{get; set;}
    }

    public class Rootobject_get_request
    {
        public ResultData_get_request ResultData { get; set; }
    }

    public class ResultData_get_request
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public Request_get_request[] REQUESTS { get; set; }
    }

    public class Request_get_request
    {
        public string NUMBER { get; set; }
        public string ID { get; set; }
        public string GUID { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string STATUS { get; set; }
        public string STATUS_ID { get; set; }
        public string STATUS_NAME { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string WORK_CAT { get; set; }
        public string WORK_KIND { get; set; }
        public string WORK_DESCR { get; set; }
        public string COMMENT { get; set; }
        public string CRDATE { get; set; }
        public string DESTINATION { get; set; }
        public string WORKDATE { get; set; }
        public string WORKBEGIN { get; set; }
        public string WORKEND { get; set; }
        public string FILES { get; set; }
        public string CUSTOM { get; set; }
        public string PAYED { get; set; }
        public string PAYMENT_SUMM { get; set; }
        public string ICON { get; set; }
        public string IS_ARCHIVE { get; set; }
    }
}
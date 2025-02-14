using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class MOBILE_MASTER_SUPPREQ
    {
        [Key]
        public long ID { get; set; }
        public string TOKENID { get; set; }
        public string LOGIN { get; set; }
        public string GUID { get; set; }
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
        public string OBJECT_ID { get; set; }
        public Nullable<int> RESPONSIBLE_ID { get; set; }
        public Nullable<int> SPECIALIST_ID { get; set; }
        public Nullable<bool> REQUEST_TYPE { get; set; }
        public Nullable<bool> CLICK_SUPERDISP { get; set; }
        public Nullable<bool> CLICK_DISP { get; set; }
        public Nullable<bool> CLICK_RESP { get; set; }
        public Nullable<bool> CLICK_SUPPDISP { get; set; }
        public Nullable<bool> CLICK_MANAGER { get; set; }
        public string Entrance_Tex { get; set; }
        public string Floor_Tex { get; set; }
        public Nullable<System.DateTime> DONE_DATE { get; set; }
        public Nullable<System.DateTime> DateClose { get; set; }
    }
}
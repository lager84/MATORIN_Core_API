using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class OBJECT
    {
        [Key]
        public int OBJECT_ID { get; set; }
        public string OBJECT_ADRESS { get; set; }
        public string OBJECT_STATUS { get; set; }
        public string OBJECT_NAME { get; set; }
        public string OBJECT_IMG { get; set; }
        public Nullable<int> DISP_ID { get; set; }
        public string KLADR_OBJECT_ID { get; set; }
        public Nullable<int> RESIDENTIAL_ID { get; set; }
        public Nullable<int> MAN_COMP_ID { get; set; }
        public string BUILT_YEAR { get; set; }
        public string MAIN_MATERIAL { get; set; }
        public string OVRL_MATERIAL { get; set; }
        public Nullable<int> FL_NUMB_MIN { get; set; }
        public Nullable<int> FL_NUMB_MAX { get; set; }
        public Nullable<bool> LIFT_IS { get; set; }
        public Nullable<bool> GARB_CH_IS { get; set; }
        public string GEN_SQUARE { get; set; }
        public string LIVE_SQUARE { get; set; }
        public Nullable<System.DateTime> METERS_DATE { get; set; }
        public Nullable<System.DateTime> PAYMENT_DATE { get; set; }
        public string MANAGER_NAME { get; set; }
        public string MANAGER_PHONE { get; set; }
        public string MANAGER_MAIL { get; set; }
        public string MANAGER_PHOTO { get; set; }
        public string OBJECT_PHOTO { get; set; }
        public Nullable<int> CLIENT_ID { get; set; }
        public Nullable<int> LOG_IN_ID { get; set; }
        public Nullable<bool> IS_DELETED { get; set; }
        public Nullable<int> PROJECT_ID { get; set; }
        public string LOTUS_GUID { get; set; }
        public Nullable<int> START_CNTR { get; set; }
        public Nullable<int> STOP_CNTR { get; set; }
        public Nullable<bool> ON_END_CNTR { get; set; }
    }
}
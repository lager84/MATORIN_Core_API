using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models
{
    public class usp_QUICK_API_add_request_prof_Result
    {
        [Key]
        public long ID { get; set; }
    }




    public class Params_Rootobject_add_request_prof
    {
        public Profrequest_add_request_prof profRequest { get; set; }
    }

    public class Profrequest_add_request_prof
    {
        public string ENTRANCE { get; set; }
        public string FILES { get; set; }
        public string FLOOR { get; set; }
        [Required]
        public string OBJECT_GUID { get; set; }
        public string REQUEST_TEXT { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ROOM_TYPE { get; set; }
        public string TOTAL_COST { get; set; }
        public SERVICE_add_request_prof[] SERVICES { get; set; }
        [Required]
        public string TOKEN_ID { get; set; }
        public string SPECIALIST_ID { get; set; }
        [Required]
        public string PLAN_END_DATE { get; set; }
        [Required]
        public string PLAN_END_TIME { get; set; }
        public string PHONE_NUMBER { get; set; }

    }

    public class SERVICE_add_request_prof
    {
        public string COST { get; set; }
        public string P_SERVICE_ID { get; set; }
        public string QUANTITY { get; set; }
        public string SERVICE_GUID { get; set; }
    }


    public class Rootobject_add_request_prof
    {
        public Resultdata_add_request_prof ResultData { get; set; }
    }

    public class Resultdata_add_request_prof
    {
        public string COUNT { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string ID { get; set; }
        public string Result { get; set; }
    }

}

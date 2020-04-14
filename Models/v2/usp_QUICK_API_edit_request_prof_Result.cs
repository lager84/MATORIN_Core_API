using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_edit_request_prof_Result
    {
        [Key]
        public string ID { get; set; }
    }

    public class Params_edit_request_prof
    {
        public string LOAD_GUID { get; set; }
        [Required]
        public string ID { get; set; }
        [Required]
        public string STATUS_ID { get; set; }
        [Required]
        public string DATE { get; set; }
        [Required]
        public string TIME { get; set; }

        
        public string PROF_DATE_TOWORK { get; set; }
        public string PROF_TIME_TOWORK { get; set; }
        public string PROF_END_DATE { get; set; }
        public string PROF_END_TIME { get; set; }

        [Required]
        public string REQUEST_NUMBER { get; set; }
        [Required]
        public string TOTAL_COST { get; set; }
        [Required]
        public string TOKEN_ID { get; set; }
        [Required]
        public string OBJECT_GUID { get; set; }
        public string ENTRANCE { get; set; }
        public string FLOOR { get; set; }
        public string ROOM_TYPE { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string REQUEST_TEXT { get; set; }
        public string FILES { get; set; }
        public string DESC_FILES_STATUS { get; set; }
        public string DESC_TEXT_STATUS { get; set; }
        public SERVICE[] SERVICES { get; set; }
    }

    public class SERVICE
    {
       // public string  REQUEST_ID { get; set; }
        public string COST { get; set; }
        public string P_SERVICE_ID { get; set; }
        public string QUANTITY { get; set; }
        public string SERVICE_GUID { get; set; }
    }

    public class Rootobject_edit_request_prof
    {
            public Resultdata_edit_request_prof ResultData { get; set; }
    }

    public class ProfRequest
    {
        public Params_edit_request_prof profRequest { get; set; }
    }

        public class Resultdata_edit_request_prof
    {
            public string COUNT { get; set; }
            public string ErrMsg { get; set; }
            public string ErrNo { get; set; }
            public string ID { get; set; }
            public string Result { get; set; }
    }



    
}

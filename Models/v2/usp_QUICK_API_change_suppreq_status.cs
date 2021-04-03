using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_change_suppreq_status_prof
    {
        [Key]
       public string REQ_GUID { get; set; }
    }

    public class Param__change_suppreq_status_prof
    {
            public string TokenID {get; set;} 
            public string REQ_GUID {get; set;} 
            public string STATUS_ID {get; set;} 
            public string DESCRIPTION {get; set;}
            public string DONE_FILES { get; set; }
    }

    public class Rootobject_change_suppreq_status_prof
    {
        public Resultdata_change_suppreq_status_prof ResultData { get; set; }
    }

    public class Resultdata_change_suppreq_status_prof
    {
        
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
    }
}
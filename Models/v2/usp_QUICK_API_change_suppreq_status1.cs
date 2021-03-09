using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_change_suppreq_status
    {
        [Key]
        public string ID { get; set; }
    }

    public class usp_QUICK_API_change_suppreq_status_param
    {
        public string tokenID { get; set; }
        public string REQ_GUID { get; set; }
        public string STATUS_ID { get; set; }
        public string DESCRIPTION { get; set; }
    }

    public class Rootobject_change_suppreq_status
    {
        public ResultData_change_suppreq_status ResultData { get; set; }
    }

    public class ResultData_change_suppreq_status
    {
       
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }

    }
}
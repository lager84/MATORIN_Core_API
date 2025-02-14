using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class SaveHFile
    {
        [Key]
        public string REQ_GUID { get; set; }
    }

    public class Rootobject_New_prof_file_request_add
    {
        public Resultdata_New_prof_file_request_add ResultData { get; set; }
    }

    public class Resultdata_New_prof_file_request_add
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string ID { get; set; }
        public string Result { get; set; }
    }

    public class Params_Rootobject_New_prof_file_request_add
    {
        public string AUTHOR { get; set; }
        public string rq { get; set; }
        public string img { get; set; }
        public string REQ_GUID { get; set; }

    }

   
}
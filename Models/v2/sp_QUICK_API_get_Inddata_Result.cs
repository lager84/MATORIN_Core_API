using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class Rootobject_Inddata_prof
    {
        public sp_QUICK_API_get_Inddata_Result[] ResultData { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
    }


    public class sp_QUICK_API_get_Inddata_Result
    {
        [Key]
        public string NUMBER { get; set; }
        public string FLOOR { get; set; }
        public string ENTRANCE { get; set; }
        public string FIRST_NAME { get; set; }
        public string PHONE { get; set; }
        public string TOKENID { get; set; }

    }

    public class sp_QUICK_API_get_Inddata_Params
    {
        public string object_id { get; set; }
        public string room { get; set; }
        public string roomT { get; set; }
    }
}
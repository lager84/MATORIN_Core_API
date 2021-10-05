using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_del_account_by_id_Result
    {
        [Key]
        public string ID { get; set; }
    }

    public class sp_QUICK_API_del_account_by_id_param
    {
        public string id { get; set; }
    }

    public class Rootobject_sp_QUICK_API_del_account_by_id
    {
        public Resultdata_sp_QUICK_API_del_account_by_id ResultData { get; set; }
    }

    public class Resultdata_sp_QUICK_API_del_account_by_id
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }

   
}
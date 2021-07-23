using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_update_profile_Result
    {
        [Key]
        public string ID { get; set; }
    }


    public class Rootobject_sp_QUICK_API_update_profile
    {
        public Resultdata_sp_QUICK_API_update_profile ResultData { get; set; }
    }

    public class Resultdata_sp_QUICK_API_update_profile
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }

    public class sp_QUICK_API_update_profile_param
    {
      // public string tokenID { get; set; }
       
       public string picture { get; set; }
       public string family_name { get; set; }
       public string name { get; set; }
       public string given_name { get; set; }
        public string email { get; set; }
    }
}
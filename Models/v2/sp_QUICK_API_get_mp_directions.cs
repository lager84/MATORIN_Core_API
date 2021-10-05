using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_mp_directions
    {

        // public long id { get; set; }
        [Key]
        public string GUID { get; set; }
        public string NAME { get; set; }
        public string ICON { get; set; }
        //public bool VISIBLE { get; set; }
        //public int? BaseDirectionGroupId { get; set; }
    }

    public class sp_QUICK_API_get_mp_directions_param
    {
        public string tokenID { get; set; }
        
    }

    public class Rootobject_sp_QUICK_API_get_mp_directions
    {
        public ResultData_get_mp_directions ResultData { get; set; }
    }

    public class ResultData_get_mp_directions
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public Resultdata_sp_QUICK_API_get_mp_directions[] DIRECTIONS { get; set; }
       
    }

    public class Resultdata_sp_QUICK_API_get_mp_directions
    {
       // public string VISIBLE { get; set; }
        public string NAME { get; set; }
        public string GUID { get; set; }
       // public string ID { get; set; }
        public string ICON { get; set; }
    }
}
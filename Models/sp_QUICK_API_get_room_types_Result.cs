using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models
{
    public class sp_QUICK_API_get_room_types_Result
    {
        [Key]
        public int ROOM_TYPE_ID { get; set; }
        public string ROOM_TYPE { get; set; }
        public bool ACCOUNT_INFO { get; set; }
    }


    public class Rootobject_get_room_types
    {
        public Resultdata_get_room_types ResultData { get; set; }
    }

    public class Resultdata_get_room_types
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public ROOM_TYPES_get_room_types[] ROOM_TYPES { get; set; }
        public string Result { get; set; }
    }

    public class ROOM_TYPES_get_room_types
    {
        public string ROOM_TYPE { get; set; }
        public string ROOM_TYPE_ID { get; set; }
        public bool ACCOUNT_INFO { get; set; }
        public object VISIBLE { get; set; }
    }

}

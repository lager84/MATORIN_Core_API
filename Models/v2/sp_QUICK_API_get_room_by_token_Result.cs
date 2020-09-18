using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_room_by_token_Result
    {
        public Int32 OBJECT_ID { get; set; }
        public string LOTUS_GUID { get; set; }
        public string ADRESS { get; set; }
        public string QR_CODES { get; set; }
        [Key]
        public string ROOM_GUID { get; set; }
        public string ROOM_TYPE { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ENTRANCE { get; set; }
        public string FLOOR { get; set; }
    }

    public class Params_get_room_by_token
    {
        public string tokenId { get; set; }
    }

    public class Rootobject__get_room_by_token
    {
        public Resultdata__get_room_by_token ResultData { get; set; }
    }

    public class Resultdata__get_room_by_token
    {

        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public SPR_ROOM_QR[] SPR_ROOM_QR { get; set;}
    }

    public class SPR_ROOM_QR
    {
        public string OBJECT_ID { get; set; }
        public string OBJECT_GUID { get; set; }
        public string ADRESS { get; set; }
        public string QR_CODES { get; set; }
        public string ROOM_GUID { get; set; }
        public string ROOM_TYPE { get; set; }
        public string ROOM_NUMBER { get; set; }
        public string ENTRANCE { get; set; }
        public string FLOOR { get; set; }
        
    }
}
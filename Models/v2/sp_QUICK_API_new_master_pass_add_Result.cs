using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_master_pass_add_Result
    {
        [Key]
        public long ID { get; set; }
    }

    public class PassRequest_param 
    { 
     public sp_QUICK_API_new_master_pass_add_param PassRequest { get; set; }
    }


    public class sp_QUICK_API_new_master_pass_add_param
    {

        public string tokenID { get; set; }
        public string login { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string phone { get; set; }
        public string comment { get; set; }
        public string FILES { get; set; }
        public string PASS_FOR { get; set; }
        public string PASS_TYPE { get; set; }
        public string DATE_FROM { get; set; }
        public string DATE_TO { get; set; }
        public PASSES_array[] PASSES { get; set; }
    }

    public class PASSES_array
    {
        public string tokenID { get; set; }
        public string login { get; set; }
        public string PERSON_CAR { get; set; }
        public string NAME { get; set; }
        public string CAR_MODEL { get; set; }
        public string CAR_NUMBER { get; set; }
        public string PARKING_TYPE { get; set; }
        public string CAR_PARKING_NUMBER { get; set; }
        public string CAR_TYPE { get; set; }
        public string phone { get; set; }
    }

    public class Rootobject_sp_QUICK_API_new_master_pass_add
    {
        public Resultdata_sp_QUICK_API_new_master_pass_add ResultData { get; set; }
    }

    public class Resultdata_sp_QUICK_API_new_master_pass_add
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string ID { get; set; }
        public string COUNT { get; set; }
    }


    public class jsonRequestString_param
    {
        public  int slcObj { get; set; }
        public int IndId_ { get; set; }
        public string Lg { get; set; }
        public string em { get; set; }
        public string Pdate { get; set; }
        public string Ptime { get; set; }
        public string spId { get; set; }
        public string Rt { get; set; }
        public string Rc { get; set; }
        public string RoomT { get; set; }
        public string NUMBER { get; set; }
        public string opl { get; set; }
        public string phn { get; set; }
        public string HReq { get; set; }
        public string indName { get; set; }
        public string TOTAL_COST { get; set; }
        public string RESPONSIBLE_ID { get; set; }
        public string RESPONSIBLE_EMAIL { get; set; }
        public string AUTHOR_COMMENT { get; set; }
        public string PERFORMER_EMAIL { get; set; }
        public string STATUS_ID { get; set; }
        public string request_type { get; set; }
        public string RequestKind { get; set; }
        public string path { get; set; }
        public string urgency { get; set; }
        public string Room { get; set; }
        public string Entrance { get; set; }
        public string Floor { get; set; }
       
    }
    public class prs_json_param
    {
        public string COST { get; set; }
        public string QUANTITY { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_NAME { get; set; }

    }

    public class otvet_json
    {
        public string result { get; set; }
        public string RequestId { get; set; }
        public string MobileN { get; set; }
    }

    
}
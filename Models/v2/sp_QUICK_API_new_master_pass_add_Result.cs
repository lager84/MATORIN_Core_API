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

}
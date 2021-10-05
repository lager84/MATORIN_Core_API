using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace MATORIN_Core_API.Models
{
    public class sp_QUICK_API_auth_prof_Result
    {
        
        public int LOG_IN_ID { get; set; }
        public string LOGIN { get; set; }
        public string ACCOUNT_NAME { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string PHOTO { get; set; }
        public string E_MAIL { get; set; }
        public string TOKENID { get; set; }
        [Key]
        public int OBJECT_ID { get; set; }
        public string OBJECT_ADRESS { get; set; }
        [ForeignKey("OBJECT_ID")]
        public string LOTUS_GUID { get; set; }
        public string PROJECT_GUID { get; set; }
        public bool IS_SUPPLIER { get; set; }
        public string SUPP_GUID { get; set; }
        public string APIurl { get; set; }
    }

    public class Params_auth_prof
    {
        [Required]
        public string login { get; set; }
        [Required]
        public string pass { get; set; }
        public string device_id { get; set; }
        
    }


    public class Rootobject_auth_prof
    {
        public Resultdata_auth_prof ResultData { get; set; }
    }

    public class Resultdata_auth_prof
    {
        public object ADDRESS { get; set; }
        public string EMAIL { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string FIO { get; set; }
        public object Flatno { get; set; }
        public string ID { get; set; }
        public string LOGIN { get; set; }
        public object Object_name { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string PHOTO { get; set; }
        public object ROOM { get; set; }
        public string Result { get; set; }
        public string TOKENID { get; set; }
        public bool IS_SUPPLIER { get; set; }
        public string SUPP_GUID { get; set; }
        public OBJECT_auth_prof[] OBJECTS{ get; set; }
        public string APIurl { get; set; }
    }

    public class OBJECT_auth_prof
    {
        public string ADDRESS { get; set; }
        public string OBJECT_GUID { get; set; }
        public string OBJECT_ID { get; set; }
        public string PROJECT_GUID { get; set; }
    }








}


using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models
{
    public class usp_QUICK_API_get_mp_services_prof_Result
    {
        [Key]
        public long id { get; set; }
        public Nullable<long> parent_id { get; set; }
        //public string PARENT_ID { get; set; }
        public string DIRECTION_GUID { get; set; }
        public string NAME { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SUPPLIER_ICON { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string SERVICE_ICON { get; set; }
        public Nullable<int> CHILDS { get; set; }
    }


    public class Rootobject_get_mp_services_prof
    {
        public Resultdata_get_mp_services_prof ResultData { get; set; }
    }

    public class Resultdata_get_mp_services_prof
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public SERVICE_get_mp_services_prof[] SERVICES { get; set; }
    }

    public class SERVICE_get_mp_services_prof
    {
        public string CHILDS { get; set; }
        public string ID { get; set; }
        public object[] IMAGES { get; set; }
        public string PARENT_ID { get; set; }
        public string DIRECTION_GUID { get; set; }
        public string NAME { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SERVICE_UNIT { get; set; }
        public object SUPPLIER_GUID { get; set; }
        public string SUPPLIER_ICON { get; set; }
    }

    public class Params_get_mp_services_prof
    {
        [Required]
        public string tokenID { get; set; }
        [Required]
        public string LOTUS_GUID { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SUPP_GUID { get; set; }

    }

}

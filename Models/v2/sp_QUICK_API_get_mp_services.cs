using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_mp_services
    {
        [Key]
        public long id { get; set; }
        public long? parent_id { get; set; }
        public string SERVICE_SUPPLIER_ID { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_COST { get; set; }
        public bool IS_DELETED { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_ICON { get; set; }
        public long? SERVICE_SORT_ORDER { get; set; }
        public int? CHILDS { get; set; }
    }

    public class sp_QUICK_API_get_mp_services_param
    {
        public string tokenID { get; set; }
        public string supplier_guid { get; set; }
        public string service_guid { get; set; }
        public string supplier_services_group_id { get; set; }
    }

    public class Rootobject_sp_QUICK_API_get_mp_services
    {
        public ResultData_get_mp_services ResultData { get; set; }
    }

    public class ResultData_get_mp_services
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public Resultdata_sp_QUICK_API_get_mp_services[] SERVICES { get; set; }

    }

    public class Resultdata_sp_QUICK_API_get_mp_services
    {
        public string SERVICE_NAME { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_COST { get; set; }
        public string IS_DELETED { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_SORT_ORDER { get; set; }
        public string CHILDS { get; set; }
        public Services_image[] IMAGES { get; set; }
    }

    public class Services_image
    {

        public string IMAGE { get; set; }
        public string IMAGE_THUMB { get; set; }
        public string DESCRIPTION { get; set; }
        public string ID { get; set; }
        public string SRV_GUID { get; set; }
    }
}
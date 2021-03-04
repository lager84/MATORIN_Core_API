using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_mp_suppliers
    {
        public string COMMENTS { get; set; }
        public string NAME { get; set; }
        public string GUID { get; set; }
        public string ICON { get; set; }
        public bool VISIBLE { get; set; }
        [Key]
        public int ID { get; set; }
        public string DIRECTION { get; set; }
        public long SupplierServicesGroupId { get; set; }
    }

    public class sp_QUICK_API_get_mp_suppliers_param
    {
       public string tokenID { get; set; }
        public string direction { get; set; }
    }

    public class Rootobject_sp_QUICK_API_get_mp_suppliers
    {
        public ResultData_get_mp_suppliers ResultData { get; set; }
    }

    public class ResultData_get_mp_suppliers
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public Resultdata_sp_QUICK_API_get_mp_suppliers[] SUPPLIERS { get; set; }

    }

    public class Resultdata_sp_QUICK_API_get_mp_suppliers
    {
        public string VISIBLE { get; set; }
        public string NAME { get; set; }
        public string GUID { get; set; }
        public string ID { get; set; }
        public string ICON { get; set; }
        public string COMMENTS { get; set; }
        public string SUPPLIER_SERVICES_GROUP_ID { get; set; }
    }
}
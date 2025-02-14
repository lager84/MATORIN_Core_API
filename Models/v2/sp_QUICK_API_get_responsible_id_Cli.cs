using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_responsible_id_Cli
    {
        public string ACCOUNT_NAME { get; set; }
        
        [Key]
        public int LOG_IN_ID { get; set; }
        public string E_MAIL{ get; set; }

        public string SERVICE_GUID { get; set; }
    }
}
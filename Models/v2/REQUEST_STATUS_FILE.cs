using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class REQUEST_STATUS_FILE
    {
        [Key]
        public int RSF_ID { get; set; }
        public int REQUEST_ID { get; set; }
        public string FILE_ADRESS { get; set; }
        public int RST_ID { get; set; }
    }
}
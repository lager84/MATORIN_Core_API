using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class PER_SCORE
    {
        [Key]
        public string SCORE_ID { get; set; }       
        public int OBJECT_ID { get; set; }
      
    }
}